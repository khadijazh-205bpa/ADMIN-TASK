using ADMİNtask.DAL.Contexts;
using ADMİNtask.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADMİNtask.Controllers;
public class HomeController : Controller
{
    
        private readonly AppDbContext _context;
        public HomeController(AppDbContext Context)
    {
        _context = Context;
    }
    public IActionResult Index()
    {


        List<Slider> sliders = _context.sliders.ToList();
        return View();

    }

}
