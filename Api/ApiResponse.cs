namespace Api
{
    public class ApiResponse<T>
    {
        public string Result { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }

        public static ApiResponse<T> Success(T data)
        {
            return new ApiResponse<T>
            {
                Result = "ok",
                Data = data,
                ErrorMessage = null
            };
        }

        // حالت شکست
        public static ApiResponse<T> Fail(string errorMessage)
        {
            return new ApiResponse<T>
            {
                Result = "error",
                Data = default,
                ErrorMessage = errorMessage
            };
        }
    }
}
