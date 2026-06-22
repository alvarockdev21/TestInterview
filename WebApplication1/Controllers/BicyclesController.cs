using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Abstraction;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BicyclesController(IBicycleRepository bicycleRepository, ILogger<BicyclesController> logger) : ControllerBase
{
    IBicycleRepository _bicycleRepository => bicycleRepository;
    ILogger<BicyclesController> _logger => logger;

    [HttpGet("getBicycles")]
    public async Task<IActionResult> getBycicles()
    {
        _logger.LogInformation("Getting bicycles from the repository.");
        var bicycles = await _bicycleRepository.GetBicyclesAsync();
        return Ok(bicycles); 
    }

    [HttpPost("createBicycle")]
    public async Task<IActionResult> CreateBicycle([FromBody] Bicycle bycicle)
    {
        _logger.LogInformation("creating bicycle information.");
        // Implement update logic here
        if(await _bicycleRepository.AddBicycleAsync(bycicle))
          return Ok();
        else
            return BadRequest();
    }

    [HttpPut("updateBicycle")]
    public async Task<IActionResult> UpdateBicycle([FromBody] Bicycle bycicle)
    {
        _logger.LogInformation("updating bicycle information.");
        // Implement update logic here
        if (await _bicycleRepository.UpdateBicycleAsync(bycicle))
            return Ok();
        else
            return BadRequest();
    }

    [HttpDelete("deleteBicycle/{id}")]
    public async Task<IActionResult> DeleteBicycle(int id)
    {
        _logger.LogInformation("deleting bicycle information.");
        // Implement update logic here
        if (await _bicycleRepository.DeleteBicycleAsync(id))
            return Ok();
        else
            return BadRequest();
    }
}
