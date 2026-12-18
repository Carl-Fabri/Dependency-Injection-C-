namespace DependencyInjection.Examples.Common;

/// <summary>
/// Utilidad de presentación para que la salida de los ejemplos sea legible.
/// <para>
/// Nota didáctica: es una clase <c>static</c> a propósito. Las utilidades sin estado y
/// sin efectos que queramos sustituir en pruebas (como formatear texto en consola)
/// no necesitan inyección. Lo que SÍ conviene inyectar son las dependencias que
/// queremos poder cambiar: bases de datos, APIs, relojes, envíos de mensajes...
/// </para>
/// </summary>
public static class ConsoleWriter
{
    public static void Header(string text)
    {
        WriteColored(ConsoleColor.Cyan, $"{Environment.NewLine}{new string('=', 70)}");
        WriteColored(ConsoleColor.Cyan, $"  {text}");
        WriteColored(ConsoleColor.Cyan, new string('=', 70));
    }

    public static void Step(string text) => WriteColored(ConsoleColor.White, $"{Environment.NewLine}> {text}");

    public static void Detail(string text) => WriteColored(ConsoleColor.Gray, $"    {text}");

    public static void Success(string text) => WriteColored(ConsoleColor.Green, $"  [OK] {text}");

    public static void Warning(string text) => WriteColored(ConsoleColor.Yellow, $"  [!] {text}");

    private static void WriteColored(ConsoleColor color, string text)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
