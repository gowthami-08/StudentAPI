
//using System.Net;
//using System.Text.Json;

//namespace MyFirstApi.Middleware;

//public class GlobalExceptionMiddleware
//{
//    private readonly RequestDelegate _next;  //req delegate passes the req to the next middleware

//    private readonly ILogger<GlobalExceptionMiddleware> _logger;

//    public GlobalExceptionMiddleware(
//        RequestDelegate next,
//        ILogger<GlobalExceptionMiddleware> logger)
//    {
//        _next = next;
//        _logger = logger;
//    }

//    // ASP.NET Core looks for this public method
//    public async Task InvokeAsync(HttpContext context)
//    {
//        try
//        {
//            await _next(context);  //passes the request 
//        }
//        catch (Exception ex)    //if error occurs it catches the error
//        {
//            _logger.LogError(ex, "An unexpected error occurred");

//            context.Response.StatusCode =
//                (int)HttpStatusCode.InternalServerError;

//            context.Response.ContentType = "application/json";

//            var response = new
//            {
//                statusCode = 500,
//                message = "An unexpected error occurred.",
//                details = "Please try again later."
//            };

//            var jsonResponse = JsonSerializer.Serialize(response); //JsonSerializer - Converts the C# objects into Json format 

//            await context.Response.WriteAsync(jsonResponse);
//        }
//    }
//}
