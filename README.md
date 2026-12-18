# Dependency-Injection-C-

### Inyección de Dependencias en C# / .NET explicada con ejemplos ejecutables

Proyecto didáctico que enseña, paso a paso, **qué es la inyección de dependencias (DI)**, **qué problema resuelve**, **cuáles son sus tipos** y **cómo se usa el contenedor oficial de .NET** (`Microsoft.Extensions.DependencyInjection`, el mismo de ASP.NET Core).

Cada concepto tiene su carpeta, su código comentado, una demostración que se ejecuta por consola y pruebas unitarias.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4) ![C#](https://img.shields.io/badge/C%23-12-239120) ![Tests](https://img.shields.io/badge/tests-xUnit-green)

---

## Tabla de contenidos

1. [Cómo ejecutarlo](#cómo-ejecutarlo)
2. [Estructura del proyecto](#estructura-del-proyecto)
3. [Conceptos previos](#conceptos-previos)
4. [01. El problema: acoplamiento fuerte](#01-el-problema-acoplamiento-fuerte)
5. [02. Inyección por constructor](#02-inyección-por-constructor-recomendada)
6. [03. Inyección por propiedad](#03-inyección-por-propiedad-setter)
7. [04. Inyección por método](#04-inyección-por-método)
8. [05. Inyección por interfaz](#05-inyección-por-interfaz)
9. [06. Anti-patrón: Service Locator](#06-anti-patrón-service-locator)
10. [07. El contenedor de DI de .NET](#07-el-contenedor-de-di-de-net)
11. [08. Ciclos de vida](#08-ciclos-de-vida-transient-scoped-y-singleton)
12. [09. Servicios con clave](#09-servicios-con-clave-keyed-services-net-8)
13. [Comparativa de los tipos de inyección](#comparativa-de-los-tipos-de-inyección)
14. [Buenas prácticas](#buenas-prácticas-aplicadas-y-recomendadas)
15. [Pruebas unitarias](#pruebas-unitarias)
16. [Referencias](#referencias)

---

## Cómo ejecutarlo

**Requisitos:** [.NET SDK 8](https://dotnet.microsoft.com/download) o superior.

```bash
git clone https://github.com/Carl-Fabri/Dependency-Injection-C-.git
cd Dependency-Injection-C-

# Menú interactivo
dotnet run --project src/DependencyInjection.Examples

# Ejecutar todos los ejemplos seguidos
dotnet run --project src/DependencyInjection.Examples -- all

# Ejecutar solo un ejemplo (por ejemplo, el 8: ciclos de vida)
dotnet run --project src/DependencyInjection.Examples -- 8

# Ejecutar las pruebas unitarias
dotnet test
```

También puedes abrir `DependencyInjection.sln` en Visual Studio o Rider.

---

## Estructura del proyecto

```
Dependency-Injection-C-/
├── DependencyInjection.sln
├── Directory.Build.props            # Reglas comunes: nullable, analizadores, warnings como errores
├── global.json                      # Versión mínima del SDK
├── src/DependencyInjection.Examples/
│   ├── Program.cs                   # Menú y punto de entrada
│   ├── Common/                      # Modelo compartido: Customer, Order, INotificationSender...
│   └── Examples/
│       ├── E01TightCoupling/        # El problema (sin DI)
│       ├── E02ConstructorInjection/ # Inyección por constructor
│       ├── E03PropertyInjection/    # Inyección por propiedad
│       ├── E04MethodInjection/      # Inyección por método
│       ├── E05InterfaceInjection/   # Inyección por interfaz
│       ├── E06ServiceLocator/       # Anti-patrón Service Locator
│       ├── E07ContainerBasics/      # Contenedor: registro y resolución
│       ├── E08Lifetimes/            # Transient, Scoped, Singleton
│       └── E09KeyedServices/        # Servicios con clave (.NET 8)
└── tests/DependencyInjection.Examples.Tests/
    ├── Fakes/                       # Dobles de prueba
    └── *Tests.cs                    # Pruebas xUnit de cada tipo de inyección
```

Todos los ejemplos comparten un mismo escenario: **una tienda que notifica a sus clientes cuando hacen un pedido**, por email o por SMS.

---

## Conceptos previos

### ¿Qué es una dependencia?

Si la clase `A` necesita usar la clase `B` para hacer su trabajo, decimos que **A depende de B**. `B` es una *dependencia* de `A`.

```csharp
public class OrderService            // A
{
    private EmailNotificationSender _sender; // B: dependencia de OrderService
}
```

### ¿Qué es la inyección de dependencias?

Es una técnica en la que **un objeto recibe desde fuera las dependencias que necesita, en lugar de crearlas él mismo**.

> "No me llames, yo te llamaré" (*Hollywood Principle*): la clase no busca ni fabrica sus dependencias; alguien se las entrega.

### Conceptos relacionados (y que suelen confundirse)

| Concepto | Qué es | Ejemplo en este proyecto |
|---|---|---|
| **DIP** (Dependency Inversion Principle) | **Principio** de diseño (la "D" de SOLID): depender de abstracciones, no de implementaciones concretas. | `OrderService` depende de `INotificationSender`, no de `EmailNotificationSender`. |
| **IoC** (Inversion of Control) | **Principio** general: el control del flujo o de la creación de objetos pasa de tu código a un framework o a otro componente. | El contenedor decide qué crear y cuándo. |
| **DI** (Dependency Injection) | **Técnica/patrón** concreto para aplicar IoC y DIP: entregar las dependencias desde fuera. | Constructor, propiedad, método, interfaz. |
| **Contenedor IoC / DI** | **Herramienta** que automatiza la DI: registra, construye, inyecta y gestiona ciclos de vida. | `Microsoft.Extensions.DependencyInjection`. |
| **Composition Root** | El **único lugar** de la aplicación donde se "conecta" todo (se eligen las implementaciones concretas). | `Program.cs` o los métodos `Run()` de los ejemplos. |

```mermaid
flowchart LR
    subgraph Sin DI
        A1[OrderService] -- new --> B1[EmailNotificationSender]
    end
    subgraph Con DI
        A2[OrderService] --> I[(INotificationSender)]
        B2[EmailNotificationSender] -. implementa .-> I
        C2[SmsNotificationSender] -. implementa .-> I
        R[Composition Root / Contenedor] -- inyecta --> A2
    end
```

### ¿Por qué usarla?

- **Bajo acoplamiento:** puedes cambiar una implementación (Email → SMS, SQL Server → PostgreSQL) sin tocar las clases que la usan.
- **Testabilidad:** en las pruebas sustituyes las dependencias reales por *fakes* o *mocks*.
- **Dependencias explícitas:** leyendo el constructor sabes qué necesita una clase.
- **Responsabilidad única:** crear objetos y usarlos son dos responsabilidades distintas.
- **Gestión centralizada de ciclos de vida** (con un contenedor).

---

## 01. El problema: acoplamiento fuerte

📁 [`Examples/E01TightCoupling`](src/DependencyInjection.Examples/Examples/E01TightCoupling)

```csharp
public sealed class TightlyCoupledOrderService
{
    // ❌ La clase crea su propia dependencia
    private readonly EmailNotificationSender _emailSender = new();

    public void PlaceOrder(Order order) =>
        _emailSender.Send(order.Customer, $"Tu pedido #{order.Id} fue registrado.");
}
```

**Problemas:**

1. Para notificar por SMS hay que **modificar** la clase (viola el principio Abierto/Cerrado).
2. **No se puede probar** de forma aislada: cada test "enviaría" un correo real.
3. La dependencia está **oculta**: el constructor no dice nada.
4. La clase controla la creación y el ciclo de vida de su dependencia.

Se suele resumir como **"new is glue"**: cada `new` de un servicio "pega" tu clase a una implementación concreta.

> ⚠️ Esto no significa que `new` sea malo siempre. Crear **objetos de datos** (`Order`, `Customer`, DTOs, `List<T>`) con `new` es correcto. Lo que conviene inyectar son los **servicios**: acceso a datos, APIs externas, envío de correos, reloj del sistema, etc.

---

## 02. Inyección por constructor (recomendada)

📁 [`Examples/E02ConstructorInjection`](src/DependencyInjection.Examples/Examples/E02ConstructorInjection)

La clase declara sus dependencias como **parámetros del constructor**. Es la forma **más usada y recomendada** en .NET.

```csharp
public sealed class OrderService
{
    private readonly INotificationSender _notificationSender; // readonly: inmutable

    public OrderService(INotificationSender notificationSender)
    {
        ArgumentNullException.ThrowIfNull(notificationSender); // cláusula de guarda
        _notificationSender = notificationSender;
    }

    public void PlaceOrder(Order order) =>
        _notificationSender.Send(order.Customer, $"Tu pedido #{order.Id} fue registrado.");
}
```

Uso manual (*Pure DI*, sin contenedor):

```csharp
var orderService = new OrderService(new SmsNotificationSender()); // Composition Root
orderService.PlaceOrder(order);
```

| ✅ Ventajas | ⚠️ A tener en cuenta |
|---|---|
| Dependencias explícitas y obligatorias | Muchos parámetros (más de 4–5) = la clase hace demasiado (*constructor over-injection*) |
| El objeto nace siempre en un estado válido | |
| Permite campos `readonly` (inmutabilidad) | |
| Fácil de probar | |
| Soportada nativamente por el contenedor de .NET | |

**Cuándo usarla:** para las dependencias **obligatorias**, es decir, casi siempre.

> 💡 Desde C# 12 puedes escribirla con **constructores primarios**: `public sealed class OrderService(INotificationSender sender) { ... }` (se usa en el ejemplo 09).

---

## 03. Inyección por propiedad (setter)

📁 [`Examples/E03PropertyInjection`](src/DependencyInjection.Examples/Examples/E03PropertyInjection)

La dependencia se expone como una **propiedad pública con `set`** y se asigna después de crear el objeto.

```csharp
public sealed class SalesReportGenerator
{
    private IAuditLogger _auditLogger = NullAuditLogger.Instance; // valor por defecto

    public IAuditLogger AuditLogger
    {
        get => _auditLogger;
        set => _auditLogger = value ?? throw new ArgumentNullException(nameof(value));
    }
}

// Uso
var generator = new SalesReportGenerator { AuditLogger = new ConsoleAuditLogger() };
```

Se combina con el patrón **Null Object** (`NullAuditLogger`, una implementación que no hace nada) para que la clase funcione aunque nadie inyecte la dependencia, sin `if (logger != null)` por todas partes.

| ✅ Ventajas | ❌ Desventajas |
|---|---|
| Ideal para dependencias **opcionales** | La dependencia no se ve en el constructor |
| Permite un valor por defecto razonable | Se puede cambiar a mitad de uso (*temporal coupling*) |
| | Riesgo de `null` si no hay valor por defecto |
| | El contenedor de Microsoft **no** la soporta automáticamente (Autofac sí) |

**Cuándo usarla:** solo para dependencias **opcionales** que tengan un buen valor por defecto (*Local Default*).

---

## 04. Inyección por método

📁 [`Examples/E04MethodInjection`](src/DependencyInjection.Examples/Examples/E04MethodInjection)

La dependencia se pasa como **parámetro del método** que la necesita.

```csharp
public sealed class CheckoutCalculator
{
    private readonly decimal _taxRate;                       // estable  -> constructor

    public CheckoutCalculator(decimal taxRate) => _taxRate = taxRate;

    public decimal CalculateFinalAmount(Order order, IDiscountPolicy discountPolicy) // varía -> método
        => discountPolicy.Apply(order.Total) * (1 + _taxRate);
}

var calculator = new CheckoutCalculator(0.18m);
calculator.CalculateFinalAmount(order, new NoDiscountPolicy());
calculator.CalculateFinalAmount(order, new PercentageDiscountPolicy(25));
```

Fíjate en que este ejemplo **combina dos tipos**: lo que no cambia (impuesto) va por constructor y lo que cambia en cada llamada (descuento) va por método.

**Cuándo usarla:**

- La dependencia **cambia en cada llamada** o depende del contexto de quien llama.
- Solo la necesita **un método**, no toda la clase.

**Dónde la verás en .NET:**

```csharp
// Minimal APIs: los servicios se inyectan en los parámetros del handler
app.MapPost("/orders", (Order order, OrderService service) => service.PlaceOrder(order));

// Controladores
public IActionResult Get([FromServices] IReportService reports) { ... }

// Middleware: InvokeAsync(HttpContext context, IMyScopedService service)
```

---

## 05. Inyección por interfaz

📁 [`Examples/E05InterfaceInjection`](src/DependencyInjection.Examples/Examples/E05InterfaceInjection)

Uno de los tres tipos "clásicos" descritos por Martin Fowler (2004). La clase **implementa una interfaz de inyección** que define un método para recibir la dependencia, y un inyector externo la usa.

```csharp
public interface INotificationSenderAware
{
    void InjectNotificationSender(INotificationSender sender);
}

public sealed class ShippingService : INotificationSenderAware
{
    private INotificationSender? _sender;
    public void InjectNotificationSender(INotificationSender sender) => _sender = sender;
}

// El inyector detecta la interfaz y entrega la dependencia
if (target is INotificationSenderAware aware)
{
    aware.InjectNotificationSender(sender);
}
```

| ✅ Ventajas | ❌ Desventajas |
|---|---|
| El contrato de inyección es explícito | **Intrusiva:** la clase implementa una interfaz solo para recibir dependencias |
| | El objeto puede usarse antes de recibirla |
| | Una interfaz por cada tipo de dependencia |

**Cuándo usarla:** prácticamente nunca en .NET moderno; se incluye porque es un tipo clásico que conviene conocer (aparece en exámenes, entrevistas y frameworks antiguos).

---

## 06. Anti-patrón: Service Locator

📁 [`Examples/E06ServiceLocator`](src/DependencyInjection.Examples/Examples/E06ServiceLocator)

**Parece** inyección, pero no lo es: la clase recibe el contenedor completo y **ella misma busca** sus dependencias.

```csharp
public sealed class OrderServiceWithLocator(IServiceProvider provider)
{
    public void PlaceOrder(Order order)
    {
        var sender = provider.GetRequiredService<INotificationSender>(); // ❌
        sender.Send(order.Customer, "...");
    }
}
```

**Por qué es un anti-patrón:**

- **Oculta las dependencias:** pedir `IServiceProvider` equivale a decir "puedo necesitar cualquier cosa".
- Los errores aparecen **en tiempo de ejecución**, cuando se ejecuta ese método, no al construir el objeto. El ejemplo lo demuestra: el servicio se crea sin problema y falla después.
- Acopla el código de negocio a la librería de DI y complica las pruebas.

**Uso aceptable:** solo en infraestructura (Composition Root, factorías, middlewares, `BackgroundService` que crea scopes con `IServiceScopeFactory`).

---

## 07. El contenedor de DI de .NET

📁 [`Examples/E07ContainerBasics`](src/DependencyInjection.Examples/Examples/E07ContainerBasics)

Un contenedor automatiza lo que en el ejemplo 02 hicimos a mano. Funciona en **tres fases**:

```csharp
// 1) REGISTRO: qué implementación corresponde a cada abstracción
var services = new ServiceCollection();
services.AddTransient<INotificationSender, EmailNotificationSender>();
services.AddTransient<OrderService>();

// 2) CONSTRUCCIÓN del proveedor (con validaciones)
using ServiceProvider provider = services.BuildServiceProvider(
    new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

// 3) RESOLUCIÓN: el contenedor crea OrderService y le inyecta su INotificationSender
var orderService = provider.GetRequiredService<OrderService>();
```

En ASP.NET Core usas exactamente lo mismo a través de `builder.Services`, y el framework resuelve los controladores, handlers y middlewares por ti.

### Formas de registro que muestra el ejemplo

| Registro | Qué hace |
|---|---|
| `AddTransient<IInterfaz, Implementacion>()` | Asocia una interfaz con su implementación. |
| Varios registros de la misma interfaz | `GetRequiredService<T>()` devuelve el **último**; `IEnumerable<T>` recibe **todos** en orden. |
| `TryAddTransient<...>()` | Registra solo si no existe ya un registro (lo usan las librerías para no pisar tu configuración). |
| `AddSingleton<T>(sp => new ...)` | **Factoría**: para constructores con valores que el contenedor no puede resolver. |
| `AddTransient<ClaseConcreta>()` | Registra una clase sin interfaz; el contenedor resuelve su constructor (*auto-wiring*). |

### `GetService` vs `GetRequiredService`

- `GetService<T>()` devuelve `null` si no está registrado.
- `GetRequiredService<T>()` lanza `InvalidOperationException`. **Prefiérelo:** falla rápido y con un mensaje claro.

### Organiza los registros con métodos de extensión

```csharp
public static IServiceCollection AddOrderNotifications(this IServiceCollection services)
{
    services.AddTransient<INotificationSender, EmailNotificationSender>();
    // ...
    return services;
}

// Program.cs queda limpio:
builder.Services.AddOrderNotifications();
```

---

## 08. Ciclos de vida: Transient, Scoped y Singleton

📁 [`Examples/E08Lifetimes`](src/DependencyInjection.Examples/Examples/E08Lifetimes)

| Lifetime | Instancias | Uso típico |
|---|---|---|
| **Transient** (`AddTransient`) | Una **nueva** cada vez que se pide | Servicios ligeros y sin estado |
| **Scoped** (`AddScoped`) | Una por **scope** (en ASP.NET Core: una por petición HTTP) | `DbContext`, unidad de trabajo, datos del usuario actual |
| **Singleton** (`AddSingleton`) | **Una sola** para toda la aplicación | Cachés, configuración, clientes compartidos. Debe ser *thread-safe* |

Salida real del ejemplo (cada Guid identifica una instancia):

```
Scope / Resolución    Transient   Scoped      Singleton
Scope 1 / #1          c91aa04a    dd5e09fc    763ed2c8
Scope 1 / #2          48b02066    dd5e09fc    763ed2c8
Scope 2 / #1          c52e1082    7b898619    763ed2c8
Scope 2 / #2          f62b10d9    7b898619    763ed2c8
```

- **Transient:** siempre distinto.
- **Scoped:** igual dentro del mismo scope, distinto entre scopes.
- **Singleton:** siempre el mismo.

### Liberación de recursos

El contenedor llama a `Dispose()` de los servicios `IDisposable` que **él creó** cuando termina su scope (o cuando se libera el proveedor, en el caso de los Singleton). No hay que hacerlo a mano.

### ⚠️ Dependencia cautiva (*Captive Dependency*)

Un servicio **Singleton que depende de uno Scoped** "atrapa" al Scoped para siempre: se compartiría entre peticiones y usuarios (imagina un `DbContext` compartido por todos).

**Regla:** un servicio solo debe depender de servicios con un ciclo de vida **igual o más largo**.

```
Singleton → Singleton
Scoped    → Scoped, Singleton
Transient → Transient, Scoped, Singleton
```

Con `ValidateScopes = true` y `ValidateOnBuild = true`, el contenedor **detecta este error al arrancar** (ASP.NET Core las activa en Development). El ejemplo lo demuestra.

---

## 09. Servicios con clave (Keyed Services, .NET 8+)

📁 [`Examples/E09KeyedServices`](src/DependencyInjection.Examples/Examples/E09KeyedServices)

Cuando hay varias implementaciones de una interfaz y una clase necesita **una concreta**, se registran con una clave:

```csharp
services.AddKeyedTransient<INotificationSender, EmailNotificationSender>(NotificationChannels.Email);
services.AddKeyedTransient<INotificationSender, SmsNotificationSender>(NotificationChannels.Sms);

public sealed class UrgentAlertService(
    [FromKeyedServices(NotificationChannels.Sms)] INotificationSender smsSender) { ... }
```

Buena práctica: guardar las claves en **constantes** (`NotificationChannels`) para evitar "cadenas mágicas".

---

## Comparativa de los tipos de inyección

| Tipo | ¿Cómo llega la dependencia? | Dependencia | ¿Soporte en el contenedor de .NET? | Recomendación |
|---|---|---|---|---|
| **Constructor** | Parámetro del constructor | Obligatoria | ✅ Sí, nativo | ⭐ Opción por defecto |
| **Propiedad** | Propiedad pública con `set` | Opcional | ❌ No (Autofac sí) | Solo opcionales con valor por defecto |
| **Método** | Parámetro de un método | Varía por llamada | ✅ En Minimal APIs, `[FromServices]`, middleware | Cuando cambia en cada llamada |
| **Interfaz** | Método definido por una interfaz de inyección | Cualquiera | ❌ No | Solo conocerla |
| *Service Locator* | La clase la busca en el contenedor | Oculta | — | ❌ Evitar en código de negocio |

---

## Buenas prácticas aplicadas (y recomendadas)

**En el diseño**

- Depender de **abstracciones** (interfaces), no de implementaciones (DIP).
- Usar **inyección por constructor** por defecto; propiedad y método solo en sus casos concretos.
- Validar dependencias con **cláusulas de guarda** (`ArgumentNullException.ThrowIfNull`) para fallar rápido.
- Guardar las dependencias en campos **`private readonly`**.
- Tener **un único Composition Root**; el resto del código no conoce el contenedor.
- Evitar el **Service Locator** en la lógica de negocio.
- Vigilar la *constructor over-injection*: muchos parámetros indican que la clase tiene demasiadas responsabilidades.
- Respetar los **ciclos de vida** (no inyectar Scoped en Singleton) y activar `ValidateScopes` / `ValidateOnBuild`.
- Agrupar registros en **métodos de extensión** `AddXxx()`.
- Usar **constantes** para las claves de los servicios con clave.
- Clases `sealed` cuando no están pensadas para herencia.

**En el proyecto**

- `Directory.Build.props` con `Nullable`, analizadores (`AnalysisLevel latest-recommended`) y **warnings tratados como errores**.
- Comentarios de documentación XML (`///`) en las piezas clave.
- Proyecto de **pruebas unitarias** separado, con patrón Arrange / Act / Assert.
- `.editorconfig` y `.gitignore` estándar de .NET.

---

## Pruebas unitarias

📁 [`tests/DependencyInjection.Examples.Tests`](tests/DependencyInjection.Examples.Tests)

```bash
dotnet test
```

Las pruebas demuestran la principal ventaja práctica de la DI: **sustituir dependencias reales por dobles de prueba**. Por ejemplo, `FakeNotificationSender` guarda los mensajes en memoria en lugar de enviarlos:

```csharp
[Fact]
public void PlaceOrder_SendsConfirmationThroughInjectedSender()
{
    // Arrange
    var fakeSender = new FakeNotificationSender();
    var service = new OrderService(fakeSender);

    // Act
    service.PlaceOrder(TestData.Order());

    // Assert
    var sent = Assert.Single(fakeSender.SentMessages);
    Assert.Contains("#42", sent.Message, StringComparison.Ordinal);
}
```

También se prueba el contenedor: el comportamiento de cada lifetime, la detección de dependencias cautivas, la sustitución de un registro por un *fake* y los servicios con clave.

> En proyectos reales se suelen generar los dobles con librerías como **Moq** o **NSubstitute**.

---

## Referencias

- [Inyección de dependencias en .NET — Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/core/extensions/dependency-injection)
- [Instrucciones de inserción de dependencias (buenas prácticas) — Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/core/extensions/dependency-injection-guidelines)
- [Inyección de dependencias en ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/es-es/aspnet/core/fundamentals/dependency-injection)
- Martin Fowler — [*Inversion of Control Containers and the Dependency Injection pattern*](https://martinfowler.com/articles/injection.html) (2004)
- Mark Seemann y Steven van Deursen — *Dependency Injection Principles, Practices, and Patterns* (Manning, 2019)

---

Autor: **Carlos Fabricio Canlla Falcon** — Desarrollador Full-Stack .NET.
