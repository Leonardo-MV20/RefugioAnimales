using System.Web;
using System.Web.Mvc;
using RefugioAnimal.Web.Filters;

namespace RefugioAnimal
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(
            GlobalFilterCollection filters)
        {
            filters.Add(new GlobalExceptionFilter());
        }
    }
}