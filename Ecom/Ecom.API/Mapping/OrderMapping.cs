using AutoMapper;
using Ecom.core.DTO;
using Ecom.core.Entites;
using Ecom.core.Entites.Order;

namespace Ecom.API.Mapping
{
    public class OrderMapping : Profile
    {
        public OrderMapping()
        {
            CreateMap<Orders,OrderToReturnDTO>()
                .ForMember(d=>d.deliveryMethod,
                o=>o.MapFrom(s=>s.deliveryMethod.Name))
                .ReverseMap()

                ;
            CreateMap<OrderItem,OrderItemDTO>().ReverseMap();
            CreateMap<ShippingAddress,ShipAddressDTO>().ReverseMap();

            CreateMap<Address,ShipAddressDTO>().ReverseMap() ;
        }
    }
}
