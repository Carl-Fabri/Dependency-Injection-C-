namespace DependencyInjection.Examples.Common;

/// <summary>
/// Cliente de la tienda. Es un <c>record</c> inmutable: solo transporta datos,
/// no tiene dependencias, por lo que NO necesita inyección de dependencias.
/// </summary>
/// <param name="Name">Nombre del cliente.</param>
/// <param name="Email">Correo al que se envían las notificaciones por email.</param>
/// <param name="Phone">Teléfono al que se envían las notificaciones por SMS.</param>
public sealed record Customer(string Name, string Email, string Phone);
