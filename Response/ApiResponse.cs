namespace Session17Api.Response
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public object Data { get; set; }
        public ApiResponse(int statuscode, string? message = null,object data=null)
        {

            StatusCode = statuscode;
            Message = message ?? GetDefaultMesaageForStatusCode(StatusCode);
            Data = data;
        }

        private string? GetDefaultMesaageForStatusCode(int state)
        {
            return state switch
            {
                200=>"Success",
                201=>"Created Successfully",
                202=>"Deleted Successfully",
                400 => "A BadRequest, You have made",
                401 => "Authourized, you are not",
                403=>"you don't have permission to do this action",
                404 => "Resource was not found",
                505 => "Errors are got tos the dark side",
                _ => null
            };
        }
    }
}
