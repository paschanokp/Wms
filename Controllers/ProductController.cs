using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.Product;

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(ApplicationDBContext db, IMapper mapper) : ControllerBase
    {
        private readonly ApplicationDBContext _db = db;
        private readonly IMapper _mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var products = await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<ProductResponseDto>>(products);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingProduct = await _db.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.ProductId == request.ProductId);

            if (existingProduct != null)
            {
                if (existingProduct.IsActive)
                {
                    return BadRequest(new { message = $"{request.ProductId} already exists" });
                }

                _mapper.Map(request, existingProduct); 
                existingProduct.IsActive = true;

                await _db.SaveChangesAsync();
                var reactivateResponse = _mapper.Map<ProductResponseDto>(existingProduct);
                return Ok(reactivateResponse);
            }
            var newProduct = _mapper.Map<Products>(request);

            newProduct.IsActive = true;
            newProduct.Inventory = 0;

            await _db.Products.AddAsync(newProduct);
            await _db.SaveChangesAsync();

            var response = _mapper.Map<ProductResponseDto>(newProduct);

            return CreatedAtAction(nameof(GetByID), new { id = newProduct.ProductId }, response); 
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (product.Inventory > 0)
            {
                return BadRequest(new { message = $"Cannot delete product {id} because it still has {product.Inventory} items in stock. Please adjust stock to 0 first." });
            }

            bool isUsedInSale = await _db.SaleOrderDetails.AnyAsync(sd => sd.ProductId == id);
            bool isUsedInPurchase = await _db.PurchaseOrders.AnyAsync(po => po.ProductId == id);

            if (isUsedInSale || isUsedInPurchase)
            {
                product.IsActive = false;
                await _db.SaveChangesAsync();
                return Ok(new { message = $"Product {id} has history. Performed Soft Delete." });
            }
            else
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
                return Ok(new { message = $"Product {id} has no history. Performed Hard Delete (Removed from DB)." });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(string id)
        {
            var product = await _db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }
            var response = _mapper.Map<ProductResponseDto>(product);

            return Ok(response);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] ProductRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState); 

            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (request.ProductId != id)
                return BadRequest(new { message = "Product ID not match" });

            var currentInventory = product.Inventory;

            _mapper.Map(request, product);

            product.Inventory = currentInventory;

            await _db.SaveChangesAsync();

            var response = _mapper.Map<ProductResponseDto>(product);
            return Ok(response);
        }
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] bool isActive)
        {
            var product = await _db.Products.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null) return NotFound();

            if (!isActive && product.Inventory > 0)
            {
                return BadRequest(new { message = $"Cannot deactivate product {id} because it still has {product.Inventory} items in stock." });
            }

            product.IsActive = isActive;
            await _db.SaveChangesAsync();

            return Ok(new { message = $"Product {id} status updated to {(isActive ? "Active" : "Inactive")}." });
        }


    }

}