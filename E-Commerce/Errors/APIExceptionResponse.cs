namespace E_Commerce.Errors
{
    public class APIExceptionResponse : APIResponse
    {

        public string? Details { get; set; }

        public APIExceptionResponse(int statuscode, string? message = null, string? details = null) : base(statuscode, message)
        {
            Details = details;
        }
    }
}
