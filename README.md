# Inventory Microservice

Proyecto de ejemplo para gestionar inventario y órdenes construido con .NET 10 y C# 14.

## Estructura del proyecto

- `Inventory.API` - API web (ASP.NET Core)
  - `Program.cs` - Configuración de servicios, DI y pipeline.
  - `Controllers/ProductsController.cs` - Endpoints para productos.
  - `Controllers/OrdersController.cs` - Endpoints para órdenes.
  - `Middleware/ExceptionMiddleware.cs` - Middleware global para manejo de excepciones.
  - `appsettings.json` - Configuración (cadena de conexión, logging).
  - `Dockerfile` - Imagen Docker para la API.

- `Inventory.Application` - Lógica de aplicación (comandos y queries)
  - `Products/Commands` - `CreateProductCommand`, `UpdateProductCommand`.
  - `Products/Queries` - `GetProductsByStatusQuery`.
  - `Orders/Commands` - `CreateOrderCommand`, `UpdateOrderStatusCommand`, `UpdateOrderPriceCommand`.
  - `Interfaces` - Contratos: `IProductRepository`, `IOrderRepository`, `IProductQueryRepository`, `IUnitOfWork`, `IAuditService`.

- `Inventory.Domain` - Entidades y enums
  - `Entities` - `Product`, `Order`, `OrderDetail`, `ProductAuditLog`.
  - `Enums` - `OrderStatus`.

- `Inventory.Infrastructure` - Implementaciones de persistencia y servicios
  - `Persistence/ApplicationDbContext.cs` - DbContext de EF Core.
  - `Repositories` - `ProductRepository`, `OrderRepository`, `ProductQueryRepository`, `UnitOfWork`.
  - `Services/AuditService.cs` - Servicio de auditoría que guarda `ProductAuditLog`.
  - `Migrations` - Migraciones EF Core incluidas.

- `Inventory.Tests` - Tests unitarios de ejemplo.

## Requisitos

- .NET 10 SDK
- SQL Server accesible (o usar contenedor SQL Server)
- (Opcional) Docker

## Configuración

La cadena de conexión está en `Inventory.API/appsettings.json` bajo `ConnectionStrings:DefaultConnection`.
Ejemplo:

```
Server=localhost,1433;Database=InventoryDb;User Id=sa;Password=TuPassword123!;TrustServerCertificate=True;Encrypt=False
```

Ajustar según el entorno.

## Base de datos y migraciones

Las migraciones ya están incluidas en `Inventory.Infrastructure/Migrations`.
Al iniciar la aplicación en modo desarrollo, `Program.cs` ejecuta automáticamente `db.Database.Migrate()` para aplicar migraciones.

Si deseas aplicar migraciones manualmente desde la consola:

1. Posicionar en la raíz de la solución.
2. Ejecutar:

```
dotnet tool restore
dotnet ef database update --project Inventory.Infrastructure --startup-project Inventory.API
```

Nota: `ProductQueryRepository` usa un procedimiento almacenado `sp_GetProductsByStatus`. Asegúrate de que ese SP exista en la base de datos si vas a usarlo.

## Endpoints API

Todos los endpoints están bajo el prefijo `api`.

- Products
  - `POST /api/products` — Crear producto
    - Request body (`CreateProductRequest`):
      ```json
      {
        "code": "P001",
        "name": "Producto A",
        "description": "Descripción",
        "price": 10.5,
        "stock": 100,
        "status": "Active"
      }
      ```
  - `PUT /api/products/{id}` — Actualizar producto (parcial mediante registro `UpdateProductRequest`)
    - Request body ejemplo (solo campos a cambiar):
      ```json
      {
        "name": "Nuevo nombre",
        "price": 12.0
      }
      ```
  - `GET /api/products/by-status/{status}` — Obtener productos por estado (usa SP `sp_GetProductsByStatus`)

- Orders
  - `POST /api/orders` — Crear orden
    - Request body (`CreateOrderRequest`):
      ```json
      {
        "items": [
          { "productId": 1, "quantity": 2, "price": 10.0 },
          { "productId": 2, "quantity": 1, "price": 5.0 }
        ]
      }
      ```
  - `PUT /api/orders/{id}/status` — Actualizar estado de la orden
    - Body: enviar un valor del `OrderStatus` (por ejemplo: `Processing`, `Shipped`)
  - `PUT /api/orders/{id}/price` — Actualizar total de la orden
    - Body: un número decimal con el nuevo total
  - `GET /api/orders/{id}` — Endpoints auxiliar (devuelve placeholder para CreatedAtAction)

## Flujo y patrones

- Se usa el patrón `Command`/`Query`:
  - Comandos en `Inventory.Application.*.Commands` realizan operaciones que mutan estado.
  - Queries en `Inventory.Application.*.Queries` consultan datos.

- Repositorios implementan las interfaces de `Inventory.Application.Interfaces` y usan `ApplicationDbContext`.

- `UnitOfWork` centraliza `SaveChangesAsync`.

- `AuditService` guarda logs de cambios de producto en `ProductAuditLogs` cuando se ejecutan actualizaciones.

- `ProductQueryRepository` ejecuta un procedimiento almacenado mediante `FromSqlRaw`.

## Manejo de errores

La API registra excepciones y devuelve una respuesta JSON con código 500 gracias a `Inventory.API/Middleware/ExceptionMiddleware.cs`. El middleware se registra con la extensión `UseExceptionMiddleware()` en `Program.cs`.

## Ejecutar la aplicación

Desde la raíz de la solución:

```
# Restaurar paquetes
dotnet restore

# Compilar
dotnet build

# Ejecutar (proyecto API)
dotnet run --project Inventory.API
```

En desarrollo, SwaggerUI está habilitado y disponible en `https://localhost:{port}/swagger`.

## Docker

Construir y ejecutar usando el `Dockerfile` en `Inventory.API`.

Ejemplo:

```
docker build -t inventory-api -f Inventory.API/Dockerfile .
docker run -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1433;Database=InventoryDb;User Id=sa;Password=TuPassword123!;TrustServerCertificate=True;Encrypt=False" -p 5000:80 inventory-api
```

Ajustar la cadena de conexión para apuntar al servidor SQL desde el contenedor.

## Tests

Ejecutar tests unitarios:

```
dotnet test
```

Los tests de ejemplo están en el proyecto `Inventory.Tests`.

## Notas importantes y recomendaciones

- Verificar que el procedimiento almacenado `sp_GetProductsByStatus` exista y tenga la firma esperada `@Status NVARCHAR(50)`.
- Mantener la cadena de conexión segura (usar secretos de usuario, variables de entorno o Azure Key Vault en producción).
- Revisar `ProductAuditLog` para adaptarlo a requerimientos de auditoría (usuario, razón, etc.).
- Validaciones de entrada y autenticación/ autorización no están implementadas — añadir según necesidad.

## Contribuir

1. Hacer fork del repositorio.
2. Crear rama feature/bugfix.
3. Abrir PR describiendo cambios.

## Licencia

Proyecto de ejemplo (sin licencia especificada). Añadir `LICENSE` si se desea.

---

Si se requiere, se puede añadir documentación adicional (diagramas, contrato OpenAPI, ejemplos de integración, despliegue CI/CD).