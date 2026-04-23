namespace ABCOnlineShopping.Exceptions
{
    // Base class for all custom exceptions
    public abstract class AppException : Exception
    {
        protected AppException(string message) : base(message) { }
        public abstract int StatusCode { get; }
        public virtual string Title => GetType().Name;
    }

    // 404 Not Found
    public sealed class NotFoundException : AppException
    {
        public NotFoundException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status404NotFound;
        public override string Title => "Not Found";
    }

    // 400 Bad Request
    public sealed class BadRequestException : AppException
    {
        public BadRequestException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status400BadRequest;
        public override string Title => "Bad Request";
    }

    // 401 Unauthorized
    public sealed class UnauthorizedAppException : AppException
    {
        public UnauthorizedAppException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status401Unauthorized;
        public override string Title => "Unauthorized";
    }

    // 409 Conflict - For stock issues
    public sealed class InsufficientStockException : AppException
    {
        public string ProductName { get; }
        public int Requested { get; }
        public int Available { get; }

        public InsufficientStockException(string productName, int requested, int available)
            : base($"Insufficient stock for {productName}. Requested: {requested}, Available: {available}")
        {
            ProductName = productName;
            Requested = requested;
            Available = available;
        }

        public override int StatusCode => StatusCodes.Status409Conflict;
        public override string Title => "Stock Conflict";
    }
}