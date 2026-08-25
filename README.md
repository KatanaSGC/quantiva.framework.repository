# Quantiva Framework Repository

Librería .NET para acceso a datos con soporte multi-motor de base de datos, construida sobre **Dapper**. Proporciona un repositorio genérico, generación automática de consultas SQL a partir de expresiones lambda, operaciones masivas y soporte de Unit of Work.

> **Nota:** el proyecto `WebApplication1` incluido en el workspace es únicamente un proyecto de pruebas/ejemplo y **no** forma parte de la librería.

## Características

- **Repositorio genérico** (`ISQLRepository` / `IDbRepository`) con operaciones CRUD, consultas, conteo y paginación.
- **Generación de consultas** a partir de expresiones lambda (`Expression<Func<T, bool>>`) o tuplas de parámetros.
- **Soporte multi-motor**: MySQL, MariaDB, PostgreSQL, SQL Server, Oracle y SQLite.
- **Inserciones masivas** con sintaxis optimizada por motor.
- **Unit of Work** opcional para transacciones.
- **Inyección de dependencias** mediante `IServiceCollection`.
- **Logging** integrado con `ILogger`.
- **Caché de metadatos** por reflexión para evitar penalizaciones de rendimiento.

## Requisitos

- .NET 8.0, 9.0 o 10.0
- Paquetes NuGet:
  - `Dapper` 2.1.79
  - `MySql.Data` 26.7.0
  - `Microsoft.Extensions.Configuration`
  - `Microsoft.Extensions.DependencyInjection.Abstractions`
  - `Microsoft.Extensions.Logging.Abstractions`

## Instalación

```bash
dotnet add package QuantiveCorp.Framework.Repository
```

## Configuración

### 1. Cadena de conexión

La cadena de conexión puede provenir de dos fuentes (`ConnectionStringSource`):

| Fuente | Descripción |
|---|---|
| `AppSettings` (por defecto) | Lee la clave `DbRepositoryConnectionString` de la configuración. |
| `EnvironmentVariable` | Lee la variable de entorno `DB_REPOSITORY_CONNECTION`. |

Ejemplo de `appsettings.json`:

```json
{
  "DbRepositoryConnectionString": "Server=localhost;Database=mydb;User=root;Password=secret;"
}
```

### 2. Registro en el contenedor de DI

```csharp
using quantiva.framework.repository;

builder.Services.AddRepository(
    builder.Configuration,
    RepositoryConfig.DatabaseType.MySQL,
    RepositoryConfig.ConnectionStringSource.AppSettings,
    useUnitOfWork: false);
```

### 3. Tipos de base de datos soportados

```csharp
public enum DatabaseType
{
    MySQL,
    SQLServer,
    PostgreSQL,
    Oracle,
    SQLite,
    MariaDB
}
```

## Uso

### Repositorio genérico (`ISQLRepository`)

```csharp
public class MiServicio
{
    private readonly ISQLRepository _repository;

    public MiServicio(ISQLRepository repository)
    {
        _repository = repository;
    }

    public async Task Ejemplo()
    {
        // Insertar (retorna el ID generado)
        var id = await _repository.Insert(new Usuario { Nombre = "Juan" });

        // Consultar por expresión lambda
        var usuario = await _repository.QuerySingle<Usuario>(u => u.Id == id);

        // Listar con filtro
        var activos = await _repository.QueryList<Usuario>(u => u.Activo == true);

        // Contar
        var total = await _repository.Count<Usuario>(u => u.Activo == true);

        // Actualizar / Eliminar
        await _repository.Update(usuario);
        await _repository.Delete(usuario);

        // Inserción masiva
        await _repository.InsertMasive(listaDeUsuarios);
    }
}
```

### Repositorio de bajo nivel (`IDbRepository`)

```csharp
public class MiServicio
{
    private readonly IDbRepository _db;

    public MiServicio(IDbRepository db) => _db = db;

    public async Task Ejemplo()
    {
        // Consulta cruda con parámetros
        var usuarios = await _db.QueryList<Usuario>(
            "SELECT * FROM usuarios WHERE activo = @activo",
            ("activo", true));

        // Paginación
        var pagina = await _db.GetAll<Usuario>(page: 1, pageSize: 10, orderKey: "Id");

        // Validar conexión
        var ok = _db.ValidateConnection();
    }
}
```

### Operadores de comparación (`DbOperator`)

```csharp
public enum DbOperator
{
    Equal,
    NotEqual,
    GreaterThan,
    LessThan,
    GreaterThanOrEqual,
    LessThanOrEqual,
    Like,
    Distinct
}
```

## Arquitectura

```
quantiva.framework.repository/
├── RepositoryConfig.cs          # Configuración y registro en DI
├── IDbRepository.cs             # Interfaz de repositorio de bajo nivel
├── DbRepository.cs              # Implementación de bajo nivel
├── BaseRepository.cs            # Helpers de generación de WHERE/parámetros
├── DatabaseConnection.cs        # Creación de conexiones
├── DatabasePagination.cs        # Utilidades de paginación
├── DbOperator.cs                # Enumeración de operadores
├── Connection/
│   └── UoW/                     # Unit of Work
├── DataSource/
│   ├── IDataSource.cs           # Abstracción de acceso a datos
│   ├── BaseDataSource.cs
│   ├── BaseDataSourceUoW.cs
│   └── SQLDataSource/           # Implementaciones por motor
├── Repository/
│   ├── ISQLRepository.cs        # Interfaz de repositorio genérico
│   ├── SQLRepository.cs         # Implementación base
│   └── *Repository.cs           # Implementaciones por motor
├── Service/
│   ├── IMasiveService.cs        # Interfaz de inserción masiva
│   └── *MasiveService.cs        # Implementaciones por motor
├── Transaction/
│   └── TransactionMiddleware.cs
└── Util/
    ├── ExpressionUtil.cs        # Traducción de expresiones lambda
    ├── ParameterUtil.cs         # Generación de parámetros
    └── SqlGeneratorUtil.cs      # Generación de consultas SQL
```

### Componentes principales

| Componente | Responsabilidad |
|---|---|
| `RepositoryConfig` | Método de extensión `AddRepository` para registrar todos los servicios en DI según el motor elegido. |
| `IDbRepository` / `DbRepository` | Repositorio de bajo nivel con CRUD, `GetAll` (con/sin paginación), `Count`, `Get` y consultas crudas. |
| `ISQLRepository` / `SQLRepository` | Repositorio genérico basado en expresiones lambda. `SQLRepository` es la base; los repositorios por motor solo sobrescriben `Insert`. |
| `IMasiveService` / `*MasiveService` | Generación de consultas de inserción masiva con sintaxis específica por motor. |
| `IDataSource` / `BaseDataSource` | Abstracción de ejecución de consultas (insert, select, update/delete). |
| `IUnitOfWork` / `UnitOfWork` | Gestión de transacciones. |
| `ExpressionUtil` | Traduce `Expression<Func<T, bool>>` a cláusula `WHERE` + parámetros. |
| `SqlGeneratorUtil` | Genera consultas `SELECT`/`INSERT`/`UPDATE`/`DELETE`/`COUNT` a partir de metadatos. |
| `ParameterUtil` | Construye cláusulas `WHERE` y `DynamicParameters` desde tuplas. |

## Modelo de datos (atributos)

La librería usa atributos de `System.ComponentModel.DataAnnotations` para mapear entidades a tablas:

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("usuarios")]
public class Usuario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; }

    [Column("correo")]
    public string Correo { get; set; }
}
```

| Atributo | Efecto |
|---|---|
| `[Table("nombre")]` | Define el nombre de la tabla (por defecto, el nombre de la clase). |
| `[Column("nombre")]` | Define el nombre de la columna (por defecto, el nombre de la propiedad). |
| `[Key]` | Marca la propiedad como clave primaria (usada en `WHERE` de `Update`/`Delete`). |
| `[DatabaseGenerated]` | Excluye la propiedad de las sentencias `INSERT`/`UPDATE` (autogenerada). |

## Soporte por motor de base de datos

### Recuperación del ID insertado

| Motor | Estrategia |
|---|---|
| MySQL | `SELECT LAST_INSERT_ID();` |
| MariaDB | `INSERT ... RETURNING id;` |
| PostgreSQL | `INSERT ... RETURNING id;` |
| SQL Server | `INSERT ... OUTPUT inserted.id VALUES ...` |
| Oracle | `SELECT "<tabla>_SEQ".CURRVAL FROM DUAL` |
| SQLite | `INSERT ... RETURNING id;` |

### Inserción masiva

| Motor | Sintaxis | Límite |
|---|---|---|
| MySQL | `INSERT INTO ... VALUES (...), (...)` | — |
| MariaDB | `INSERT INTO ... VALUES (...), (...)` | — |
| PostgreSQL | `INSERT INTO ... VALUES (...), (...)` | — |
| SQL Server | `INSERT INTO ... VALUES (...), (...)` | 1000 filas |
| Oracle | `INSERT ALL ... SELECT * FROM DUAL` | — |
| SQLite | `BEGIN TRANSACTION; INSERT ...; COMMIT;` | 500 filas |

## Versiones mínimas de base de datos

| Motor | Versión mínima | Nota |
|---|---|---|
| MySQL | 5.6+ (recomendado 8.0+) | No soporta `RETURNING` |
| MariaDB | 10.5+ | `RETURNING` desde 10.5 |
| PostgreSQL | 9.5+ (recomendado 13+) | |
| SQL Server | 2008+ (recomendado 2016+) | |
| Oracle | 11g+ (recomendado 19c+) | Requiere secuencia `<tabla>_SEQ` |
| SQLite | 3.35+ | `RETURNING` desde 3.35 |

## Unit of Work

```csharp
builder.Services.AddRepository(
    builder.Configuration,
    RepositoryConfig.DatabaseType.MySQL,
    useUnitOfWork: true);
```

Cuando `useUnitOfWork` es `true`, se registra `IUnitOfWork` y el `IDataSource` transaccional (`MySQLDataSourceUoW`).

```csharp
public class MiServicio
{
    private readonly IUnitOfWork _uow;
    private readonly ISQLRepository _repository;

    public MiServicio(IUnitOfWork uow, ISQLRepository repository)
    {
        _uow = uow;
        _repository = repository;
    }

    public async Task Transaccion()
    {
        _uow.BeginTransaction();
        try
        {
            await _repository.Insert(new Usuario { Nombre = "A" });
            await _repository.Insert(new Usuario { Nombre = "B" });
            _uow.Commit();
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }
}
```

## Notas

- **Oracle**: la recuperación del ID asume la convención de secuencia `<nombre_tabla>_SEQ`. Si tus secuencias usan otro nombre, ajusta `OracleRepository.Insert`.
- **SQL Server**: el insert masivo lanza `ArgumentException` si se superan las 1000 filas.
- **SQLite**: el insert masivo lanza `ArgumentException` si se superan las 500 filas.
- **MySQL**: no soporta `RETURNING` en `INSERT`, por lo que usa `LAST_INSERT_ID()` en una segunda consulta.
- **`TransactionMiddleware`**: actualmente es un esqueleto (no implementa lógica de transacción por request).

## Licencia

Propiedad de QuantiveCorp.
