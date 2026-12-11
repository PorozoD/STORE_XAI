using Microsoft.AspNetCore.Mvc;

namespace Store_Xai.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}