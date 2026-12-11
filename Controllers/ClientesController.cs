using Microsoft.AspNetCore.Mvc;

namespace Store_Xai.Controllers
{
    public class ClientesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}