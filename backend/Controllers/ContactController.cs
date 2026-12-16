using AkutvantAPI.Data;
using AkutvantAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AkutvantAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController(ApplicationDbContext context) : ControllerBase
{
    // POST: api/contact
    [HttpPost]
    public async Task<IActionResult> CreateContact(ContactRequest request)
    {
        context.ContactRequests.Add(request);
        await context.SaveChangesAsync();

        return Ok(new { received = true });
    }
}
