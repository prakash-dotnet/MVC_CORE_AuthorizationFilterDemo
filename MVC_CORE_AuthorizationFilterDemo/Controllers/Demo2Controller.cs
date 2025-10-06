using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC_CORE_AuthorizationFilterDemo.Controllers
{
    public class Demo2Controller : Controller
    {
        // With Authorization Filter (Action Method level) for SecureMethod
        public string NonSecureMethod()
        {
            return "It is a non-secure method";
        }
        [Authorize] //Requires authentication for the SecureMethod 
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
