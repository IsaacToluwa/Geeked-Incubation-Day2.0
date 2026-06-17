using System.Web;
using System.Web.Mvc;

namespace _22461594_Geeked_Day2._1
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
