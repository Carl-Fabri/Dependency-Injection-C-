namespace DependencyInjection.Examples.Common;

/// <summary>
/// Pedido realizado por un cliente. Es el modelo de dominio que usan todos los ejemplos.
/// </summary>
/// <param name="Id">Identificador del pedido.</param>
/// <param name="Customer">Cliente que realizó el pedido.</param>
/// <param name="Total">Importe total del pedido.</param>
public sealed record Order(int Id, Customer Customer, decimal Total);
