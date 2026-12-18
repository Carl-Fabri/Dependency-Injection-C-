using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E07ContainerBasics;

/// <summary>
/// Recibe TODAS las implementaciones registradas de <see cref="INotificationSender"/>.
/// <para>
/// Si se registran varias implementaciones de la misma interfaz, el contenedor puede inyectar
/// <c>IEnumerable&lt;T&gt;</c> con todas ellas, en el orden en que se registraron.
/// Muy útil para patrones como Composite, pipelines, validadores o handlers de eventos.
/// </para>
/// </summary>
public sealed class BroadcastNotifier
{
    private readonly IReadOnlyList<INotificationSender> _senders;

    public BroadcastNotifier(IEnumerable<INotificationSender> senders)
    {
        ArgumentNullException.ThrowIfNull(senders);

        // Materializamos la secuencia una sola vez para no enumerarla (y resolverla) varias veces.
        _senders = senders.ToList();
    }

    public int ChannelCount => _senders.Count;

    public void Broadcast(Customer customer, string message)
    {
        foreach (INotificationSender sender in _senders)
        {
            sender.Send(customer, message);
        }
    }
}
