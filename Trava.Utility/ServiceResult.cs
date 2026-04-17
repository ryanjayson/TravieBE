namespace Trava.Utility
{
    public class ServiceResult<T>
    {
        public T? Data { get; private set; }
        public bool IsSuccess { get; private set; }
        public string? ErrorMessage { get; private set; }
        public ErrorType ErrorType { get; init; } //= this.ErrorType.None;
        
        // Static method for successful results
        public static ServiceResult<T> Success(T data)
        {
            return new ServiceResult<T>
            {
                Data = data,
                IsSuccess = true
            };
        }

        // Static method for failed results
        public static ServiceResult<T> Failure(ErrorType type, string errorMessage)
        {
            return new ServiceResult<T>
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                ErrorType = type,
            };
        }


    }
}
