using quantiva.framework.repository.Repository;
using subscriptions.api.Model;

namespace subscriptions.api.Repository;

public class ProductRepository(ISQLRepository repository)
{
    private const string Database = "mydatabase";

    public async Task<int> Crear(Product product)
        => await repository.Insert(product, Database);

    public async Task<Product?> Obtener(int id)
        => await repository.QuerySingle<Product>(p => p.idProducto == id, Database);

    public async Task<IEnumerable<Product>> Listar()
        => await repository.QueryList<Product>(Database);

    public async Task<int> Actualizar(Product product)
        => await repository.Update(product, Database);

    public async Task<int> Eliminar(Product product)
        => await repository.Delete(product, Database);
}
