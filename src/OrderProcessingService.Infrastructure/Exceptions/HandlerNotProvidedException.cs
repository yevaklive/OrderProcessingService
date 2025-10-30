using System;

namespace OrderProcessingService.Infrastructure.Exceptions;

public class HandlerNotProvidedException(string argument, string? message = null)
    : Exception(message ?? DefaultMessage)
{
    private const string DefaultMessage = "No handler was provided for this message type";

    public string Argument { get; } = argument;
}
