using day10.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace day10.Controllers;


[ApiController]
[Route("data/[controller]")]
[Authorize]
public class DataController: ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public DataController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpGet("trail")]
    public ActionResult<string> GetData()
    {
        return Ok("ok");
    }
}
