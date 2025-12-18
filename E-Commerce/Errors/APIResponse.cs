namespace E_Commerce.Errors
{
    public class APIResponse
    {
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }

        public APIResponse(int statuscode,string? errormessage = null) 
        {
            StatusCode = statuscode;
            ErrorMessage = errormessage ?? GetDefaultMessageForStatusCode(statuscode);
           
        }

        private string? GetDefaultMessageForStatusCode(int statuscode)
        {
            return statuscode switch
            {
                200 => "Complete Successfully",
                400 => "A Bad Request, You Have Made",
                401 => "Authorized, You Are Not",
                404 => "Resource Are Not Found",
                500 => "Errors Are the Path To Dark Side,Errors Lead To Anger, Anger Lead To Hate",
                _ => null
            };
        }
    }
}
