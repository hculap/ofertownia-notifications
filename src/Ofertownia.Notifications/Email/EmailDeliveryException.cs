namespace Ofertownia.Notifications.Email;

/// <summary>The mail server could not be reached or did not accept the message.</summary>
public sealed class EmailDeliveryException(string message, Exception? innerException = null)
    : Exception(message, innerException);
