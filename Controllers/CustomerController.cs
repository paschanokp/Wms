using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.Customer;

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(ApplicationDBContext db, IMapper mapper) : ControllerBase
    {
        private readonly ApplicationDBContext _db = db;
        private readonly IMapper _mapper = mapper;

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            var customers = await _db.Customers
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = _mapper.Map<IEnumerable<CustomerResponseDto>>(customers);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existingCustomer = await _db.Customers
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.CusId == request.CusId);

            if (existingCustomer != null)
            {
                if (existingCustomer.IsActive)
                {
                    return BadRequest(new { message = $"{request.CusId} already exists" });
                }

                _mapper.Map(request, existingCustomer);
                existingCustomer.IsActive = true;

                await _db.SaveChangesAsync();
                var reactivateResponse = _mapper.Map<CustomerResponseDto>(existingCustomer);
                return Ok(reactivateResponse);
            }

            var newCustomer = _mapper.Map<Customers>(request);
            newCustomer.IsActive = true;

            await _db.Customers.AddAsync(newCustomer);
            await _db.SaveChangesAsync();

            var response = _mapper.Map<CustomerResponseDto>(newCustomer);

            return CreatedAtAction(nameof(GetByID), new { id = newCustomer.CusId }, response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var customer = await _db.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            bool hasHistory = await _db.SaleOrders.AnyAsync(so => so.CusId == id);

            if (hasHistory)
            {
                customer.IsActive = false; 
                await _db.SaveChangesAsync();
                return Ok(new { message = $"Customer {id} has order history. Performed Soft Delete." });
            }
            else
            {
                _db.Customers.Remove(customer); 
                await _db.SaveChangesAsync();
                return Ok(new { message = $"Customer {id} has no history. Performed Hard Delete." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(string id)
        {
            var customer = await _db.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CusId == id && c.IsActive); 

            if (customer == null)
            {
                return NotFound();
            }
            var response = _mapper.Map<CustomerResponseDto>(customer);

            return Ok(response);
        }
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] bool isActive)
        {
            var customer = await _db.Customers
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.CusId == id);

            if (customer == null) return NotFound(new { message = $"Customer {id} not found." });

            if (!isActive)
            {
                bool hasPendingOrders = await _db.SaleOrders
                    .AnyAsync(s => s.CusId == id && s.Status == 0); 

                if (hasPendingOrders)
                {
                    return BadRequest(new { message = $"Cannot deactivate customer {id} because they have pending orders." });
                }
            }

            customer.IsActive = isActive;
            customer.UpdatedAt = DateTime.Now; 

            await _db.SaveChangesAsync();

            return Ok(new { message = $"Customer {id} status updated to {(isActive ? "Active" : "Inactive")}." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CustomerRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (request.CusId != id)
            {
                return BadRequest(new { message = "Customer ID in body does not match URL" });
            }

            var customer = await _db.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            _mapper.Map(request, customer);

            await _db.SaveChangesAsync();

            var response = _mapper.Map<CustomerResponseDto>(customer);
            return Ok(response);
        }
    }
}