using Microsoft.AspNetCore.Mvc;

namespace SecureCloudEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public PublicConfigController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var browserKey = _configuration["GoogleMaps:BrowserKey"] ?? string.Empty;

        return Ok(new
        {
            googleMapsBrowserKey = browserKey
        });
    }
}
