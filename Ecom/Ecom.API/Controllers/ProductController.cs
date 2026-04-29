using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;
using Ecom.core.Interfaces;
using Ecom.core.Services;
using Ecom.core.Sharing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{

    public class ProductController : BaseController
    {

        private readonly IImageManagementService service;
        public ProductController(IUnitOfWork work, IMapper mapper,IImageManagementService service) : base(work, mapper)
        {
            this.service = service;

        }

        [HttpGet("get-all")]
        public async Task<IActionResult> get([FromQuery]ProductParams productParams)
        {
            try
            {



                var product = await work.ProductReposiry
                    .GetAllAsync(productParams);

                


                
                return Ok(new Pagination<ProductDTO>(productParams.pageNumber,productParams.pageSize, product.TotalCount, product.products));

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }
        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> getById(int id)
        {

            try
            {
                var product= await work.ProductReposiry.GetByIdAsync(id,x=>x.Category,x=>x.Photos);
                var res = mapper.Map<ProductDTO>(product);

                if (product is null) return BadRequest(new ResponseAPI(400,"product is null"));
                return Ok(res);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpPost ("Add-Product")]
        public async Task<IActionResult> add(AddProductDTO ProductDTO)
        {
            try
            {
                await work.ProductReposiry.AddAsync(ProductDTO);
                return Ok( new ResponseAPI(200,"goood"));

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        
        
        }
        [HttpPut("Updae-Product")]
        public async Task<IActionResult> update(UpdateProductDTO updateProductDTO) {

            try
            {
                await work.ProductReposiry.UpdateAsync(updateProductDTO);
                return Ok(new ResponseAPI(200,"goood"));    

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("delete-product/{id}")]
        public async Task<IActionResult> delete(int id)
        {
            try
            {
                var Product = await work.ProductReposiry.GetByIdAsync(id,x=>x.Photos,x=>x.Category);

                await work.ProductReposiry.DeleteAsync(Product);
                return Ok(new ResponseAPI(200,"goood"));

            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }
    }
}
