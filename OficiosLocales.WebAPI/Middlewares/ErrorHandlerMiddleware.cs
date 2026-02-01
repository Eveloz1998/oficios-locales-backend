using OficiosLocales.Application.Wrappers;
using System.Net;
using System.Text.Json;

namespace OficiosLocales.WebAPI.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var message = error.Message;
                if (error.InnerException != null)
                {
                    message = error.InnerException.Message;
                    if (error.InnerException.InnerException != null)
                    {
                        message = error.InnerException.InnerException.Message;
                    }
                }

                var responseModel = new Response<string>()
                {
                    Succeeded = false,
                    Message = message
                };

                var result = JsonSerializer.Serialize(responseModel);
                await response.WriteAsync(result);
            }
        }
    }
}