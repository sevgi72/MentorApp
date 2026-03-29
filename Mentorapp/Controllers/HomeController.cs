using Mentorapp.Data;
using Mentorapp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorapp.Controllers
{
    public class HomeController(MentorappDbContext context) : Controller
    {
        
        public async Task<IActionResult> Index()
        {

            var slider = await context.Sliders.FirstOrDefaultAsync();
            HomeVm homeVm = new HomeVm
            {
                Slider = slider
            };
            
            return View(homeVm);
        }
    }
}
