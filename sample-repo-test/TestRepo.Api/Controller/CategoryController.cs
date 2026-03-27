using Microsoft.AspNetCore.Mvc;
using TetPee.Service.Category;

namespace TestRepo.Api.Controller;
[ApiController]
[Route("[controller]")]
public class CategoryController : ControllerBase
{
    private readonly IService _categoryService;
    public CategoryController(IService categoryService)
    {
        _categoryService = categoryService;
    }
    
    [HttpPost("")]
    public async Task<IActionResult> CreateCategory(Request.CreateCategory request)
    {
        var result = await _categoryService.CreateCategory(request);
        return Ok(result);
    }

    [HttpGet("")]
    public async Task<IActionResult> GetCategory()
    {
        var result = await _categoryService.GetCategory();
        return Ok(result);
    }
    
    [HttpGet("{parentId}/childrent")]
    public async Task<IActionResult> GetCategoryById(Guid parentId)
    {
        var result = await _categoryService.GetCategoryById(parentId);
        return Ok(result);
    }
}