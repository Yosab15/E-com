//using Ecom.core.Entites;
//using Ecom.core.Interfaces;
//using StackExchange.Redis;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace Ecom.infrastructure.Repositries
//{
//    public class CustomerBasketRepositry : ICustomerBasketRepositry
//    {

//        private readonly IDatabase _database;
//        public CustomerBasketRepositry(IConnectionMultiplexer redis)
//        {
//            _database = redis.GetDatabase();
//        }

//        public Task<bool> DeleteBasketAsunc(string id)
//        {
//            return _database.KeyDeleteAsync(id);
//        }

//        public async Task<CustomerBasket> GetBasketAsync(string id)
//        {
//            var result=await _database.StringGetAsync(id);
//            if (!string.IsNullOrEmpty(result))
//            {
//                return JsonSerializer.Deserialize<CustomerBasket>(result);

//            }
//            return null;

//        }

//        public async Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
//        {
//            var _basket= await _database.StringSetAsync(basket.Id, JsonSerializer.Serialize(basket),TimeSpan.FromDays(3));

//            if (_basket)
//            {
//                return await GetBasketAsync(basket.Id);
//            }
//            return null;

//        }
//    }
//}

using Ecom.core.Entites;
using Ecom.core.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class CustomerBasketRepositry : ICustomerBasketRepositry
    {
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _expiry = TimeSpan.FromDays(3);

        public CustomerBasketRepositry(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<bool> DeleteBasketAsunc(string id)
        {
            _cache.Remove(id);
            return Task.FromResult(true);
        }

        public Task<CustomerBasket> GetBasketAsync(string id)
        {
            _cache.TryGetValue(id, out CustomerBasket basket);
            return Task.FromResult(basket);
        }

        public Task<CustomerBasket> UpdateBasketAsync(CustomerBasket basket)
        {
            _cache.Set(basket.Id, basket, _expiry);
            return Task.FromResult(basket);
        }
    }
}