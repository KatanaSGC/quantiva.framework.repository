using Microsoft.AspNetCore.Mvc;
using subscriptions.api.Repository;

namespace subscriptions.api.Model;

[ApiController]
[Route("[controller]")]
public class TestController(PlanRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var buscarPlan = await repository.Get(30);
        buscarPlan.Activo = !buscarPlan.Activo;
        buscarPlan.Descripcion = "test";
        
        await  repository.Actualizar(buscarPlan);
        
        return Ok();
    }
}