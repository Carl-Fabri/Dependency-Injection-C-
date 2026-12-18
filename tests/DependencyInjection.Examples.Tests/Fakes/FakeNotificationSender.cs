using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Tests.Fakes;

/// <summary>
/// DOBLE DE PRUEBA (Fake / Spy) de <see cref="INotificationSender"/>.
/// <para>
/// En lugar de enviar correos o SMS reales, guarda los mensajes en memoria para que el test
/// pueda verificarlos. Esto SOLO es posible porque las clases reciben la dependencia
/// por inyección: con el acoplamiento fuerte del ejemplo 01 no podríamos sustituirla.
/// </para>
/// <para>En proyectos grandes se suelen usar librerías como Moq o NSubstitute para generar estos dobles.</para>
/// </summary>
public sealed class FakeNotificationSender : INotificationSender
{
    private readonly List<(Customer Customer, string Message)> _sentMessages = [];

    public string Channel => "Fake";

    public IReadOnlyList<(Customer Customer, string Message)> SentMessages => _sentMessages;

    public void Send(Customer customer, string message) => _sentMessages.Add((customer, message));
}
