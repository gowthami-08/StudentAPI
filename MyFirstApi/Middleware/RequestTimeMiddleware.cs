using System.Diagnostics;
namespace MyFirstApi.Middleware
{
    public class RequestTimeMiddleware
    {
        //ReqDelagate rep the next component in the req pipeline
        //it tells our middleware where to send the req next 
        private readonly RequestDelegate _next;

        //Ilogger is used to record the information about our appilcation 
        private readonly ILogger<RequestTimeMiddleware> _logger;

        //Constructor 
        public RequestTimeMiddleware(
            RequestDelegate next,
            ILogger<RequestTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        
        //InvokeSync is a method which called when the requesst reaches the middleware
        //HttpConext conatains all the current http req and responses
        public async Task InvokeAsync(HttpContext context)
        {
            var startTime = DateTime.Now;

            var stopTime = Stopwatch.StartNew();

            _logger.LogInformation(
                "Request started: {Method} {Path} at {startTime}",
                 context.Request.Method,
                 context.Request.Path,
                 startTime
                 );
            try
            {
                //passes the req to the next middleware in the pipeline
                await _next(context);
            }
            finally
            {
                stopTime.Stop();

                _logger.LogInformation(
                   "Request completed: {Method} {Path}, Status: {StatusCode}, Time Taken: {ElapsedMilliseconds} ms",
                   context.Request.Method,
                   context.Request.Path,
                   context.Response.StatusCode,
                   stopTime.ElapsedMilliseconds
               );
            }
        }
    }
}
