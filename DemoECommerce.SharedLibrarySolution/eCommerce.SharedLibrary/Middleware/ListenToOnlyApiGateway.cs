using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.SharedLibrary.Middleware
{
    public class ListenToOnlyApiGateway(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            // extract specific headers from the request.
            var signedHeader = context.Request.Headers["Api-Gateway"];

            // Null means the reuest is not coming from the API Gateway.
            if (signedHeader.FirstOrDefault() is null)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("This service is only available through the API Gateway.");
                return;
            }
            else
            {
                await next(context);
            }

        }
    }
}
