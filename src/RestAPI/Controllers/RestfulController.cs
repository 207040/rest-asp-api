using Microsoft.AspNetCore.Mvc;

namespace RestAPI.Controllers
{
    /*
     * Reference:
     * API Design Best Practices (used as a guideline for designing this API)
     * https://learn.microsoft.com/en-us/azure/architecture/best-practices/api-design
     */
    public class RestfulController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
