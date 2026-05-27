using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace NetKubernets.Middleware
{
    public class MiddlewareExeception : Exception
    {
        public HttpStatusCode Code { get; set; }
        public object? Errors { get; set; }

        public MiddlewareExeception(HttpStatusCode code, object? errors = null)
        {
            Code =code;
            Errors = errors;
        }
    }
}