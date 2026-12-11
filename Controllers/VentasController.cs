using Microsoft.AspNetCore.Mvc;
namespace Store_Xai.Controllers
{
    public class VentasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}