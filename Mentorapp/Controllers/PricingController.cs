using Mentorapp.Data;
using Mentorapp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorapp.Controllers
{
    public class PricingController(MentorappDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var pricings=context.Pricings
                .Include(p => p.PricingServices)
                .ThenInclude(ps => ps.Service)
                .ToList();
            var services=context.Services.ToList();
            PricingVm pricingVm = new PricingVm
            {
                Pricings = pricings,
                Services = services
            };
            return View(pricingVm);
        }
    }
}
