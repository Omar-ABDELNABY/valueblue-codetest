namespace Movies.Domain.Exceptions;

public class MovieSearchRequestLogItemNotFoundException(string message, Exception? innerException = null)
    : Exception(message, innerException);
