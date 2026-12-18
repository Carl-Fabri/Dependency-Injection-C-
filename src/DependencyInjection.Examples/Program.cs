using System.Globalization;
using System.Text;
using DependencyInjection.Examples.Examples;
using DependencyInjection.Examples.Examples.E01TightCoupling;
using DependencyInjection.Examples.Examples.E02ConstructorInjection;
using DependencyInjection.Examples.Examples.E03PropertyInjection;
using DependencyInjection.Examples.Examples.E04MethodInjection;
using DependencyInjection.Examples.Examples.E05InterfaceInjection;
using DependencyInjection.Examples.Examples.E06ServiceLocator;
using DependencyInjection.Examples.Examples.E07ContainerBasics;
using DependencyInjection.Examples.Examples.E08Lifetimes;
using DependencyInjection.Examples.Examples.E09KeyedServices;
using DependencyInjection.Examples.Common;

// ======================================================================================
//  Punto de entrada.
//  Uso:
//    dotnet run --project src/DependencyInjection.Examples          -> menú interactivo
//    dotnet run --project src/DependencyInjection.Examples -- all   -> ejecuta todos
//    dotnet run --project src/DependencyInjection.Examples -- 2     -> ejecuta solo el 02
// ======================================================================================

Console.OutputEncoding = Encoding.UTF8;

// Cultura fija para que los importes se muestren igual en cualquier máquina (S/ 250.00).
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("es-PE");
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-PE");

IExample[] examples =
[
    new TightCouplingExample(),
    new ConstructorInjectionExample(),
    new PropertyInjectionExample(),
    new MethodInjectionExample(),
    new InterfaceInjectionExample(),
    new ServiceLocatorExample(),
    new ContainerBasicsExample(),
    new LifetimesExample(),
    new KeyedServicesExample(),
];

string? selection = args.Length > 0 ? args[0] : AskForSelection(examples);

if (string.Equals(selection, "all", StringComparison.OrdinalIgnoreCase) || string.IsNullOrWhiteSpace(selection))
{
    foreach (IExample example in examples)
    {
        RunExample(example);
    }

    return 0;
}

IExample? selected = int.TryParse(selection, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)
    ? examples.FirstOrDefault(example => example.Number == number)
    : null;

if (selected is null)
{
    ConsoleWriter.Warning($"Opción no válida: '{selection}'. Usa un número del 1 al {examples.Length} o 'all'.");
    return 1;
}

RunExample(selected);
return 0;

static void RunExample(IExample example)
{
    ConsoleWriter.Header($"{example.Number:00}. {example.Title}");
    example.Run();
}

static string? AskForSelection(IReadOnlyList<IExample> examples)
{
    ConsoleWriter.Header("Inyección de Dependencias en C# / .NET — Ejemplos");
    foreach (IExample example in examples)
    {
        Console.WriteLine($"  {example.Number}. {example.Title}");
    }

    Console.Write($"{Environment.NewLine}Elige un ejemplo (1-{examples.Count}) o ENTER para ejecutarlos todos: ");
    return Console.ReadLine()?.Trim();
}
