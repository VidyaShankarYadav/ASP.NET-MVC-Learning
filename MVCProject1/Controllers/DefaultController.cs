using System.Web.Mvc;

namespace MVCProject1.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        public string Index()
        {
            return "hello";
        }
        public string Test()
        {
            return "test is called";
        }
    }
}