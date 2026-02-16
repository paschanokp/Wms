using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestfulAPI_WMS.Data;
using RestfulAPI_WMS.Models.DTOs.SaleOrderDetail;

namespace RestfulAPI_WMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleOrderDetailsController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;

        public SaleOrderDetailsController(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleOrderDetailResponseDto>>> GetDetails([FromQuery] string? productId)
        {
            var query = _context.SaleOrderDetails
                .IgnoreQueryFilters()
                .Include(d => d.Product)  
                .Include(d => d.SaleOrder) 
                .AsQueryable();

            if (!string.IsNullOrEmpty(productId))
            {
                query = query.Where(d => d.ProductId == productId);
            }

            var details = await query.ToListAsync();

            return Ok(_mapper.Map<IEnumerable<SaleOrderDetailResponseDto>>(details));
        }

        [HttpGet("ByOrder/{saleId}")]
        public async Task<ActionResult<IEnumerable<SaleOrderDetailResponseDto>>> GetDetailsByOrderId(int saleId)
        {
            var details = await _context.SaleOrderDetails
                .IgnoreQueryFilters()
                .Include(d => d.Product)
                .Where(d => d.SaleId == saleId)
                .ToListAsync();

            if (!details.Any())
            {
                return NotFound("ไม่พบรายการสินค้าในบิลนี้");
            }

            return Ok(_mapper.Map<IEnumerable<SaleOrderDetailResponseDto>>(details));
        }
    }
}