using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC_CORE_AuthorizationFilterDemo.Controllers
{
    [Authorize]
    public class Demo3Controller : Controller
    {
        // With Authorization Filter (Controller level)
        //Methods with AllowAnonymous attribute
        //[AllowAnonymous]
        public string NonSecureMethod()
        {
            return "It is a non-secure method";
        }
        public string SecureMethod()
        {
            return "This is a SecureMethod";
        }
        //[AllowAnonymous]
        public string Login()
        {
            return "This is the Login Page";
        }
    }
}
