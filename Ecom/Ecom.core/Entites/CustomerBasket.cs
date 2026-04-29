using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Ecom.core.Entites
{
    public class CustomerBasket
    {
        public CustomerBasket()
        {
            
        }
        public CustomerBasket(string id)
        {
            Id = id;
        }
        [JsonPropertyName("id")]
        public string Id { get; set; }//key


       


        [JsonPropertyName("basketItems")]
        public List<BasketItem> BasketItems { get; set; } = new List<BasketItem>();     //value

        
        

    }
}
