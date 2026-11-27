namespace Elysium.Operations.Domain.Common;

public class DomainException(string message) : Exception(message);

/// <summary>A request lost the race for the last place(s) in a shelter. Maps to HTTP 409.</summary>
public class CapacityExceededException(string message) : DomainException(message);

/// <summary>An operation is not allowed in the current state (e.g. completing an unaccepted task). Maps to HTTP 409.</summary>
public class InvalidStateException(string message) : DomainException(message);
