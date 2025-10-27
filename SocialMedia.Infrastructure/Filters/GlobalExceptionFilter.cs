using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SocialMedia.Core.Exceptions;
using System.Net;

namespace SocialMedia.Infrastructure.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            HttpStatusCode status;
            string title;
            string detail;

            if (context.Exception is BussinesException bussinesException)
            {
                status = HttpStatusCode.BadRequest;
                title = "Bad Request";
                detail = bussinesException.Message;
            }
            else
            {
                status = HttpStatusCode.InternalServerError;
                title = "Internal Server Error";
                detail = context.Exception.Message;
            }

            var validation = new
            {
                status = (int)status,
                title,
                detail
            };

            var json = new
            {
                errors = new[] { validation }
            };

            context.Result = new ObjectResult(json)
            {
                StatusCode = (int)status
            };
            context.ExceptionHandled = true;
        }
    }
}
