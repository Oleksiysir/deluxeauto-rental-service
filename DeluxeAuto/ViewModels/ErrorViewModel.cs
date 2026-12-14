namespace DeluxeAuto.ViewModels
{
    public class ErrorViewModel
    {
        public int Code { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string? RequestId { get; init; }

        public static ErrorViewModel For(int code, string? requestId) => code switch
        {
            400 => new ErrorViewModel
            {
                Code = 400, RequestId = requestId, Title = "The request could not be processed",
                Message = "If you were sending a form, the page may have expired. Go back, reload it and try again."
            },
            404 => new ErrorViewModel
            {
                Code = 404, RequestId = requestId, Title = "This road leads nowhere",
                Message = "The page you are looking for does not exist, was moved, or the address contains a typo."
            },
            >= 500 => new ErrorViewModel
            {
                Code = code, RequestId = requestId, Title = "Something went wrong on our side",
                Message = "An unexpected error occurred. Please try again in a moment."
            },
            _ => new ErrorViewModel
            {
                Code = code, RequestId = requestId, Title = $"Error {code}",
                Message = "The request could not be completed."
            }
        };
    }
}
