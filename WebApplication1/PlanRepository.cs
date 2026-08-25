using quantiva.framework.repository.Repository;
using subscriptions.api.Model;

namespace subscriptions.api.Repository;


public class PlanRepository(ISQLRepository repository)
{
    public async Task<int> Crear(PlanModel plan)
        => await repository.Insert(plan);

    public async Task<int> Actualizar(PlanModel plan)
        => await repository.Update(plan);

    public async Task<int> ContarCodigosDistintos()
    {
        var query = "SELECT COUNT(DISTINCT CodigoPlan) FROM planes";
        return await repository.RawQuery<int>(query, "medilog_plans");
    }

    public async Task<PlanModel?> Get(int id)
        => await repository.QuerySingle<PlanModel>(p => p.Id == id);

    public async Task<PlanModel?> BuscarPorNombre(string nombre)
        => await repository.QuerySingle<PlanModel>(p => p.Nombre == nombre && p.Activo == true);
}