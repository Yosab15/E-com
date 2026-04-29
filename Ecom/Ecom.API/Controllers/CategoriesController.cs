using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.DTO;
using Ecom.core.Entites.Product;
using Ecom.core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{

    public class CategoriesController : BaseController
    {
        public CategoriesController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }



        [HttpGet("Get-All-category")]
        public async Task<IActionResult> get()
        {
            try
            {
                var categories = await work.CategoryRepositry.GetAllAsync();
                if (categories == null || categories.Count == 0)
                    return BadRequest(new ResponseAPI(400,"bad request"));
                
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet ("get-by-id/{id}")]
        public async Task<IActionResult> getById(int id)
        {
            try
            {
                var category = await work.CategoryRepositry.GetByIdAsync(id);
                if (category == null)
                    return NotFound($"Category with ID {id} not found.");
                
                return Ok(category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost ("Add-category")]
        public async Task<IActionResult> add(CategoryDTO categoryDTO)
        {
            try {
                var category = mapper.Map<Category>(categoryDTO);
                await work.CategoryRepositry.AddAsync(category);
                return Ok (new ResponseAPI(200,"Category added successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut ("update-category")]
        public async Task<IActionResult> update(UpdateCategoryDTO CategoryDTO)
        {
            try
            {
                var category = mapper.Map<Category>(CategoryDTO);
                await work.CategoryRepositry.UpdateAsync(category);
                return Ok(new {massage = "Category updated successfully." });

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete ("delete-category/{id}")]
        public async Task<IActionResult> delete(int id)
        {
            try
            {
                await work.CategoryRepositry.DeleteAsync(id);
                return Ok("Category deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }

}
