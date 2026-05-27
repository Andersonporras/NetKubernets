using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NetKubernets.Middleware
{
    public class ManagerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ManagerMiddleware?> _logger;

        public ManagerMiddleware(RequestDelegate next,ILogger<ManagerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }catch (Exception ex)
            {
                await ManagerExceptionAsync(context, ex, _logger);
            }
        }

        private async Task ManagerExceptionAsync(HttpContext context,Exception ex, ILogger<ManagerMiddleware> logger)
        {
            object? errors = null;

            switch (ex)
            {
                case MiddlewareExeception me : 
                 logger.LogError(ex,"Middleware error");
                 errors = me.Errors;
                 context.Response.StatusCode = (int)me.Code;
                 break;

                 case Exception e :
                 logger.LogError(ex,"Error in the server");
                 errors = string.IsNullOrWhiteSpace(e.Message)? "Error" : e.Message;
                 context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                 break;
            }

            context.Response.ContentType = "application/json";
            var results = string.Empty;
            if(errors != null)
            {
                results = JsonConvert.SerializeObject(new {errors});
            }
            await context.Response.WriteAsync(results);
        }
    }
}