namespace MovieCollectionAPI.DTOs
{
    public class BaseResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static BaseResponse<T> SuccessResponse(T data, string? message = null)
        {
            return new BaseResponse<T>
            {
                Success = true,
                Message = message ?? "Operation completed successfully",
                Data = data
            };
        }

        public static BaseResponse<T> ErrorResponse(string errorMessage, List<string>? errors = null)
        {
            return new BaseResponse<T>
            {
                Success = false,
                Message = errorMessage,
                Errors = errors ?? new List<string>()
            };
        }
    }
}
