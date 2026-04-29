using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.Entites;
using Ecom.core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{

    public class BasketsController : BaseController
    {
        public BasketsController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }

        [HttpGet("get-basket-item/{id}")]
        public async Task<IActionResult> get(string id) { 
        
            var result= await work.CustomerBasket.GetBasketAsync(id);
            if (result is null)
            {
                return Ok(new CustomerBasket());
                
            }
            return Ok(result);
        }
        [HttpPost("update-basket")]
        public async Task<IActionResult>add(CustomerBasket basket)
        {
            // Debug: log the received basket
            Console.WriteLine($"Received basket Id: {basket.Id}");
            Console.WriteLine($"Basket items count: {basket.BasketItems?.Count ?? 0}");
            if (basket.BasketItems != null)
            {
                foreach (var item in basket.BasketItems)
                {
                    Console.WriteLine($"Item: {item.Name}, Quantity: {item.Quantity}, Price: {item.Price}");
                }
            }

            var _basket = await work.CustomerBasket.UpdateBasketAsync(basket);
            return Ok(basket);

        }

        [HttpDelete("delete-basket-item/{id}")]
        public async Task<IActionResult> delete(string id)
        {
           var result= await work.CustomerBasket.DeleteBasketAsunc(id);
            return result? Ok( new ResponseAPI(200,"item deleted") )
                :BadRequest( new ResponseAPI(400)) ;

        }

    }
}
