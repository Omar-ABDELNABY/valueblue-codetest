namespace Movies.Domain.Exceptions;

public class DataStoreException(string message, Exception? innerException = null)
    : Exception(message, innerException);
