using Microsoft.AspNetCore.Mvc;
using quantiva.framework.repository.Repository;
using subscriptions.api.Model;

namespace subscriptions.api.Controllers;

[ApiController]
[Route("[controller]")]
public class RepositoryTestController(ISQLRepository repo) : ControllerBase
{
    private const string Db = "mydatabase";

    [HttpGet("all-methods")]
    public async Task<IActionResult> TestAllMethods()
    {
        var log = new List<string>();
        var code = $"T-{Guid.NewGuid():N}"[..10];

        // 1. Insert
        var p = new Product { internalCode = code, partNumber = "PN-X", descripcion = "test" };
        var id = await repo.Insert(p, Db);
        log.Add($"1. Insert -> id={id}");

        // 2. QuerySingle (predicate)
        var q1 = await repo.QuerySingle<Product>(x => x.idProducto == id, Db);
        log.Add($"2. QuerySingle(predicate) -> {q1?.internalCode}");

        // 3. QueryList (predicate)
        var q2 = await repo.QueryList<Product>(x => x.partNumber == "PN-X", Db);
        log.Add($"3. QueryList(predicate) -> {q2.Count()} filas");

        // 4. QuerySingle (params)
        var q3 = await repo.QuerySingle<Product>(Db, ("internalCode", code));
        log.Add($"4. QuerySingle(params) -> {q3?.internalCode}");

        // 5. QueryList (params)
        var q4 = await repo.QueryList<Product>(Db, ("partNumber", "PN-X"));
        log.Add($"5. QueryList(params) -> {q4.Count()} filas");

        // 6. Count (predicate)
        var c1 = await repo.Count<Product>(x => x.partNumber == "PN-X", Db);
        log.Add($"6. Count(predicate) -> {c1}");

        // 7. Count (params)
        var c2 = await repo.Count<Product>(Db, ("partNumber", "PN-X"));
        log.Add($"7. Count(params) -> {c2}");

        // 8. Update
        q1!.descripcion = "actualizado";
        var upd = await repo.Update(q1, Db);
        log.Add($"8. Update -> {upd} fila(s)");

        // 9. InsertMasive
        var masivo = new List<Product>
        {
            new() { internalCode = $"{code}-A", partNumber = "PN-M", descripcion = "m1" },
            new() { internalCode = $"{code}-B", partNumber = "PN-M", descripcion = "m2" }
        };
        var insM = await repo.InsertMasive(masivo, Db);
        log.Add($"9. InsertMasive -> {insM} fila(s)");

        // 10. RawQuery (predicate)
        var rq1 = await repo.RawQuery<Product>("SELECT * FROM mydatabase.Products", Db, x => x.idProducto == id);
        log.Add($"10. RawQuery(predicate) -> {rq1?.internalCode}");

        // 11. RawQueryList (predicate)
        var rq2 = await repo.RawQueryList<Product>("SELECT * FROM mydatabase.Products", Db, x => x.partNumber == "PN-M");
        log.Add($"11. RawQueryList(predicate) -> {rq2.Count()} filas");

        // 12. RawQuery (params)
        var rq3 = await repo.RawQuery<Product>("SELECT * FROM mydatabase.Products", Db, ("internalCode", code));
        log.Add($"12. RawQuery(params) -> {rq3?.internalCode}");

        // 13. RawQueryList (params)
        var rq4 = await repo.RawQueryList<Product>("SELECT * FROM mydatabase.Products", Db, ("partNumber", "PN-M"));
        log.Add($"13. RawQueryList(params) -> {rq4.Count()} filas");

        // 14. RawExecute (params) - borra los masivos
        await repo.RawExecute<Product>("DELETE FROM mydatabase.Products", Db, ("partNumber", "PN-M"));
        var afterDel = await repo.Count<Product>(Db, ("partNumber", "PN-M"));
        log.Add($"14. RawExecute(params) -> quedan {afterDel} con PN-M");

        // 15. RawExecute (predicate) - borra el principal
        await repo.RawExecute<Product>("DELETE FROM mydatabase.Products", Db, x => x.idProducto == id);
        var afterDel2 = await repo.Count<Product>(Db, ("internalCode", code));
        log.Add($"15. RawExecute(predicate) -> quedan {afterDel2} con code");

        // 16. Delete (entidad)
        var p2 = new Product { internalCode = $"{code}-C", partNumber = "PN-D", descripcion = "d" };
        var id2 = await repo.Insert(p2, Db);
        p2.idProducto = id2;
        var del = await repo.Delete(p2, Db);
        log.Add($"16. Delete -> {del} fila(s) (id={id2})");

        return Ok(log);
    }

    [HttpGet("benchmark")]
    public async Task<IActionResult> Benchmark(int n = 1000)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        // 1. Inserts individuales
        var ids = new List<int>(n);
        for (var i = 0; i < n; i++)
        {
            var p = new Product { internalCode = $"B-{Guid.NewGuid():N}"[..12], partNumber = "PN-B", descripcion = "bench" };
            ids.Add(await repo.Insert(p, Db));
        }
        var insertTime = sw.ElapsedMilliseconds;

        // 2. QuerySingle por id
        sw.Restart();
        foreach (var id in ids)
        {
            await repo.QuerySingle<Product>(x => x.idProducto == id, Db);
        }
        var querySingleTime = sw.ElapsedMilliseconds;

        // 3. QueryList (predicate)
        sw.Restart();
        await repo.QueryList<Product>(x => x.partNumber == "PN-B", Db);
        var queryListTime = sw.ElapsedMilliseconds;

        // 4. Count
        sw.Restart();
        await repo.Count<Product>(x => x.partNumber == "PN-B", Db);
        var countTime = sw.ElapsedMilliseconds;

        // 5. Update
        sw.Restart();
        var all = (await repo.QueryList<Product>(x => x.partNumber == "PN-B", Db)).ToList();
        foreach (var p in all)
        {
            p.descripcion = "updated";
            await repo.Update(p, Db);
        }
        var updateTime = sw.ElapsedMilliseconds;

        // 6. Delete
        sw.Restart();
        foreach (var p in all)
        {
            await repo.Delete(p, Db);
        }
        var deleteTime = sw.ElapsedMilliseconds;

        return Ok(new
        {
            n,
            insert_ms = insertTime,
            insert_ops_per_sec = Math.Round(n / (insertTime / 1000.0), 1),
            querySingle_ms = querySingleTime,
            querySingle_ops_per_sec = Math.Round(n / (querySingleTime / 1000.0), 1),
            queryList_ms = queryListTime,
            count_ms = countTime,
            update_ms = updateTime,
            update_ops_per_sec = Math.Round(n / (updateTime / 1000.0), 1),
            delete_ms = deleteTime,
            delete_ops_per_sec = Math.Round(n / (deleteTime / 1000.0), 1)
        });
    }
}
