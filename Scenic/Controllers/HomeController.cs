using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scenic.Data;
using Scenic.Models;
using Scenic.ViewModels;

namespace Scenic.Controllers
{
    public class HomeController : Controller
    {
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            
            List<People> peoples = await _context.Peoples.Where(p=>!p.IsDeleted).ToListAsync();

            HomeVM homeVM = new HomeVM()
            {
                People = peoples
            };
                
            return View(homeVM);
        }
    }
}
