using RefugioAnimal.Infrastructure.Logging;
using System;
using System.Web.Mvc;

namespace RefugioAnimal.Web.Filters
{
    public class GlobalExceptionFilter : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled)
            {
                return;
            }

            try
            {
                var ruta = filterContext.HttpContext.Server
                    .MapPath("~/App_Data/Logs");

                Logger.Error(ruta, filterContext.Exception);
            }
            catch (Exception)
            {
            }

            filterContext.ExceptionHandled = true;

            filterContext.Result = new ViewResult
            {
                ViewName = "Error"
            };

            filterContext.HttpContext.Response.Clear();

            filterContext.HttpContext.Response.StatusCode = 500;

            filterContext.HttpContext.Response
                .TrySkipIisCustomErrors = true;
        }
    }
}