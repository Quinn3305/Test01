using Microsoft.AspNetCore.Mvc;
using TetPee.Service.Seller;

namespace TestRepo.Api.Controller;
[ApiController]
[Route("[controller]")]
public class SellerController: ControllerBase
{
    private readonly IService _sellerService;
    
    public SellerController(IService sellerService)
    {
        _sellerService = sellerService;
    }

    [HttpPost("")]
    public async Task<IActionResult> CreateSeller(Request.CreateSeller request)
    {
        var seller = await _sellerService.CreateSeller(request);
        return Ok(seller);
    }
}