using AutoMapper;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;
using Ecom.core.Interfaces;
using Ecom.core.Services;
using Ecom.core.Sharing;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Ecom.infrastructure.Repositries
{
    public class ProductReposiry : GenericRepositry<Product>, IProductReposiry
    {
        private readonly AppDbContext context;
        private readonly IMapper mapper;
        private readonly IImageManagementService imageManagementService;


        public ProductReposiry(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService) : base(context)
        {
            this.context = context;
            this.mapper = mapper;
            this.imageManagementService = imageManagementService;
        }

        public async Task<ReturnProductDTO> GetAllAsync(ProductParams productParams)
        {
            var query = context.Products
                .Include(m => m.Category)
                .Include(m => m.Photos)
                .AsNoTracking();

            // filtering by word
            if (!string.IsNullOrEmpty(productParams.Search))
            {
                var searchWords = productParams.Search.Split(' ');
                query = query.Where(m => searchWords.All(Word =>
                    m.Name.ToLower().Contains(Word.ToLower())
                    || m.Description.ToLower().Contains(Word.ToLower())
                ));
            }

            // filtering by CategoryId
            if (productParams.CategoryId.HasValue)
            {
                query = query.Where(m => m.CategoryId == productParams.CategoryId);
            }

            if (!string.IsNullOrEmpty(productParams.sort))
            {
                query = productParams.sort switch
                {
                    "PriceAscn" => query.OrderBy(m => m.NewPrice),
                    "PriceDce" => query.OrderByDescending(m => m.NewPrice),
                    _ => query.OrderBy(m => m.Name),
                };
            }

            ReturnProductDTO returnProductDTO = new ReturnProductDTO();
            returnProductDTO.TotalCount = await query.CountAsync(); 

            query = query.Skip((productParams.pageSize) * (productParams.pageNumber - 1)).Take(productParams.pageSize);

            var products = await query.ToListAsync(); 
            returnProductDTO.products = mapper.Map<List<ProductDTO>>(products); 

            return returnProductDTO;
        }
        public async Task<bool> AddAsync(AddProductDTO ProductDTO)
        {
            if (ProductDTO == null) return false;

            var product = mapper.Map<Product>(ProductDTO);

          //creat pramiter
            var outputId = new SqlParameter
            {
                ParameterName = "@NewProductId",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            // using stored 
            await context.Database.ExecuteSqlRawAsync(
                "EXEC SP_AddProduct @Name, @Description, @OldPrice, @NewPrice, @CategoryId, @NewProductId OUT",
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Description", product.Description),
                new SqlParameter("@OldPrice", product.OldPrice),
                new SqlParameter("@NewPrice", product.NewPrice),
                new SqlParameter("@CategoryId", product.CategoryId),
                outputId
            );

            context.ChangeTracker.Clear();
           
            var newProductId = (int)outputId.Value;

            
            var ImagePath = await imageManagementService.AddImageAsync(ProductDTO.Photo, ProductDTO.Name);
            var photo = ImagePath.Select(Path => new Photo
            {
                ImageName = Path,
                ProductId = newProductId,
            }).ToList();

            await context.Photos.AddRangeAsync(photo);
            await context.SaveChangesAsync();

            return true;
        }



        public async Task<bool> UpdateAsync(UpdateProductDTO updateProductDTO)
        {
            if (updateProductDTO is null)
            {
                return false;
            }
            var FindProduct = await context.Products.Include(m => m.Category)
                .Include(m => m.Photos).FirstOrDefaultAsync(m => m.Id == updateProductDTO.Id);
            if (FindProduct is null)
            {
                return false;
            }
            mapper.Map(updateProductDTO, FindProduct);
            var FindPhoto = await context.Photos.Where(m => m.ProductId == updateProductDTO.Id).ToListAsync();
            foreach (var item in FindPhoto)
            {
                imageManagementService.DeletImageAsync(item.ImageName);
            }
            context.Photos.RemoveRange(FindPhoto);
            var ImagePath = await imageManagementService.AddImageAsync(updateProductDTO.Photo, updateProductDTO.Name);
            var photo = ImagePath.Select(Path => new Photo
            {
                ImageName = Path,
                ProductId = updateProductDTO.Id,
            }).ToList();

            await context.Photos.AddRangeAsync(photo);
            await context.SaveChangesAsync();
            return true;


        }
        public async Task DeleteAsync(Product product)
        {
            var photo = await context.Photos
                 .Where(m => m.ProductId == product.Id).ToListAsync();

            foreach (var item in photo)
            {
                imageManagementService.DeletImageAsync(item.ImageName);
            }
            context.Products.Remove(product);
            await context.SaveChangesAsync();
        }

    }
}
