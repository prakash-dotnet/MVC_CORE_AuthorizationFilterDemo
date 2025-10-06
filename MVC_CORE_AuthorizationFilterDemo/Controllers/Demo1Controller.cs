using Microsoft.AspNetCore.Mvc;

namespace MVC_CORE_AuthorizationFilterDemo.Controllers
{
    public class Demo1Controller : Controller
    {
        // Without Authorization Filter
        public string NonSecureMethod()
        {
            return "It is a non-secure method";
        }
        public string SecureMethod()
        {
            return "This is a SecureMethod";
        }
        public string Login()
        {
            return "This is the Login Page";
        }
    }
}
