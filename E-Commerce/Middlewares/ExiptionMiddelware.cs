using E_Commerce.Errors;
using Microsoft.AspNetCore.Http;
using System;
using System.Net;
using System.Text.Json;


namespace E_Commerce.Middlewares
{
    public class ExpiationMiddleware  // Create middleware By convention
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExpiationMiddleware> logger;
        private readonly IHostEnvironment env;

        public ExpiationMiddleware(RequestDelegate next, ILogger<ExpiationMiddleware> logger, IHostEnvironment env)
        {
            this.next = next;
            this.logger = logger;
            this.env = env;
        }

        public async Task Invoke(HttpContext context)
        {

            try
            {
                await next.Invoke(context);
            }
            catch (Exception ex)
            {


                //development
                logger.LogError(ex, ex.Message);
                // log exception in (Database | Files) Production

                //2 in header
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                //1 in body

                var ResponseBody = env.IsDevelopment() ? new APIExceptionResponse(StatusCodes.Status500InternalServerError, ex.Message, ex?.StackTrace.ToString())
                                     : new APIExceptionResponse(StatusCodes.Status500InternalServerError);
                var options = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var Json = JsonSerializer.Serialize(ResponseBody, options);
                await context.Response.WriteAsync(Json);
            }


        }

    }
}
