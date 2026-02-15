using AutoMapper;
using RestfulAPI_WMS.Models;
using RestfulAPI_WMS.Models.DTOs.Customer;
using RestfulAPI_WMS.Models.DTOs.Product;
using RestfulAPI_WMS.Models.DTOs.PurchaseOrder;
using RestfulAPI_WMS.Models.DTOs.StockTransaction;

namespace RestfulAPI_WMS.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //Product Model
            // Request
            CreateMap<ProductRequestDto, Products>(); 

            // Response
            CreateMap<Products, ProductResponseDto>()
                .ForMember(dest => dest.StockStatus, opt => opt.MapFrom(src =>
                    src.Inventory <= 0 ? "สินค้าหมด" :
                    src.Inventory <= src.MinStock ? "สินค้าใกล้หมด" : 
                    "ปกติ"));
            //StockTransactions 
            CreateMap<StockTransactionRequestDto, StockTransactions>();

            CreateMap<StockTransactions, StockTransactionResponseDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null? src.Product.ProductName : "N/A"))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src =>
                    src.TransactionType == 1 ? "Purchase" :
                    src.TransactionType == 2 ? "Sale" : "Adjustment"));

            //Customers Model
            CreateMap<CustomerRequestDto, Customers>(); 
            CreateMap<Customers, CustomerResponseDto>();

            //PurchaseOrders Model
            CreateMap<PurchaseOrderRequestDto, PurchaseOrders>()
                .ForMember(dest => dest.PurchaseId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Total, opt => opt.Ignore())
                .ForMember(dest => dest.UnitPrice, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            CreateMap<PurchaseOrders, PurchaseOrderResponseDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src =>
                src.Product != null ? src.Product.ProductName : "(Deleted Product)"))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src =>
                src.Product != null ? src.Product.Unit : "-"))
                .ForMember(dest => dest.PurchasePrice, opt => opt.MapFrom(src =>
                src.Product != null ? src.Product.PurchasePrice : 0m))
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src =>
                src.Status == 0 ? "Pending" :
                src.Status == 1 ? "Received" : "Cancelled"));

        }
    }
}
