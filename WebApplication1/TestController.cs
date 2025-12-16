using Microsoft.AspNetCore.Mvc;
using quantiva.framework.repository;

namespace WebApplication1;

[ApiController]
[Route("[controller]")]
public class TestController(IDbRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Users>> Get()
    {
        return await repository.GetAllAsync<Users>();
    }

    [HttpPost]
    public async Task<IActionResult> Post()
    {
        var user = new Users
        {
            Username = "new_user_" + DateTime.Now.Ticks,
            CreatedAt = DateTime.Now
        };
        
        var result = await repository.InsertAsync(user);
        
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = new Users
        {
            Id = id,
            Username = "new_user_" + DateTime.Now.Microsecond,
            CreatedAt = DateTime.Now
        };
        
        var result = await repository.DeleteAsync(user);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id)
    {
        var user = new Users
        {
            Id = id,
            Username = "new_user_" + DateTime.Now.Microsecond,
            CreatedAt = DateTime.Now
        };
        
        var result = await repository.UpdateAsync(user);
        return Ok(result);
    }

}