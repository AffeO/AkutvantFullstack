using AkutvantAPI.Data;
using AkutvantAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AkutvantAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController(ApplicationDbContext context
    ) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateBooking(BookingRequest request)
    {
        context.BookingRequests.Add(request);
        await context.SaveChangesAsync();

        return Ok(new { received = true });
    }
}
