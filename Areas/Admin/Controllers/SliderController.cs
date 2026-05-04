using ADMİNtask.DAL.Contexts;
using ADMİNtask.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADMİNtask.Areas.Admin.Controllers;





    [Area("Admin")]
public class SliderController : Controller
{
    private readonly AppDbContext _context;
    public SliderController(AppDbContext context)
    {
        _context = context;
    }
    





    public IActionResult Index()
    {

        List<Slider> sliders = _context.sliders.ToList();

    
        return View(sliders);
    }
    
}