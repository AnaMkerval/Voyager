using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Voyager.Application.Errors
{
    public class VoyagerExceptions:Exception
    {
        public string Code { get; }
        public HttpStatusCode StatusCode { get; }

        public VoyagerExceptions(string message, string code = "APP_ERROR", HttpStatusCode statusCode = HttpStatusCode.BadRequest)
            : base(message)
        {
            Code = code;
            StatusCode = statusCode;
        }
    }
}
