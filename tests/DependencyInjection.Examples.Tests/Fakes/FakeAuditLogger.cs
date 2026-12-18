using DependencyInjection.Examples.Examples.E03PropertyInjection;

namespace DependencyInjection.Examples.Tests.Fakes;

/// <summary>Doble de prueba que registra las entradas de auditoría en memoria.</summary>
public sealed class FakeAuditLogger : IAuditLogger
{
    private readonly List<string> _entries = [];

    public IReadOnlyList<string> Entries => _entries;

    public void Log(string entry) => _entries.Add(entry);
}
