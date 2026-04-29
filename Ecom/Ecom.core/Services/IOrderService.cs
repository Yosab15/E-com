using Ecom.core.DTO;
using Ecom.core.Entites.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.core.Services
{
    public interface IOrderService
    {
        Task<Orders> CreatOrdersAsync(OrderDTO orderDTO, string BuerEmail);
        Task<IReadOnlyList<OrderToReturnDTO>> GetAllOrdersForUserAsync(string BuerEmail);
        Task<OrderToReturnDTO> GetOrderByIdAsync(int Id,string BuerEmail);
        Task <IReadOnlyList<DeliveryMethod>> GetDeliveryMethodAsync(); 
    }
}
