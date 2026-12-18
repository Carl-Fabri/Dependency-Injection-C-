namespace DependencyInjection.Examples.Examples;

/// <summary>
/// Contrato común de cada demostración, para que <c>Program</c> pueda listarlas y ejecutarlas
/// de forma uniforme sin conocer los detalles de cada una.
/// </summary>
public interface IExample
{
    /// <summary>Número del ejemplo (coincide con la carpeta E01, E02...).</summary>
    int Number { get; }

    /// <summary>Título que se muestra en el menú.</summary>
    string Title { get; }

    /// <summary>Ejecuta la demostración y escribe el resultado en consola.</summary>
    void Run();
}
