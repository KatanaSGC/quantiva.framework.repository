using Microsoft.AspNetCore.Mvc;
using subscriptions.api.Model;
using subscriptions.api.Repository;

namespace subscriptions.api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(ProductRepository repository) : ControllerBase
{
    [HttpGet("test-crud")]
    public async Task<IActionResult> TestCrud()
    {
        var result = new List<string>();

        // 1. Insert
        var nuevo = new Product
        {
            internalCode = $"CODE-{Guid.NewGuid():N}"[..8],
            partNumber = "PN-001",
            descripcion = "Producto de prueba"
        };
        var id = await repository.Crear(nuevo);
        result.Add($"1. Insert -> id = {id}");

        // 2. QuerySingle (leer por id)
        var leido = await repository.Obtener(id);
        result.Add($"2. QuerySingle -> {leido?.internalCode} / {leido?.descripcion}");

        // 3. QueryList (listar todos)
        var todos = await repository.Listar();
        result.Add($"3. QueryList -> {todos.Count()} registros");

        // 4. Update
        leido!.descripcion = "Actualizado por CRUD test";
        await repository.Actualizar(leido);
        var actualizado = await repository.Obtener(id);
        result.Add($"4. Update -> {actualizado?.descripcion}");

        // 5. Delete
        await repository.Eliminar(leido);
        var eliminado = await repository.Obtener(id);
        result.Add($"5. Delete -> {(eliminado is null ? "eliminado correctamente" : "ERROR: sigue existiendo")}");

        return Ok(result);
    }
}
