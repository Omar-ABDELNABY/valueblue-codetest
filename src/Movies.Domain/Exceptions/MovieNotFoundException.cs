namespace Movies.Domain.Exceptions;

public class MovieNotFoundException(string message, Exception? innerException = null)
    : Exception(message, innerException);
