namespace Ecom.API.Helper
{
    public class ResponseAPI
    {
        public ResponseAPI(int statusCode, string message=null)
        {
            StatusCode = statusCode;
            Message = message ?? GetMassageFromStatusCode (StatusCode);
        }
        private string GetMassageFromStatusCode(int statusCode)
        {
            return statusCode switch
            {
                200 => "OK",
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Not Found",
                500 => "Server Error",
                _ => "Unknown Status"
            };
        }
        public int StatusCode { get; set; }
        public string? Message { get; set; }

    }
}
