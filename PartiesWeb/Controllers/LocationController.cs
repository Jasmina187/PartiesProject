using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartiesData;
using PartiesData.Entities;

namespace PartiesWeb.Controllers
{
    public class LocationController : Controller
    {
        private readonly PartiesProjectContext partiesProjectContext;
        public LocationController(PartiesProjectContext PartiesProjectContext)
        {
            partiesProjectContext = PartiesProjectContext;
        }
        public async Task<IActionResult> Index()
        {
            var location = await partiesProjectContext.Locations.ToListAsync();
            return View(location);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Location location)
        {
            await partiesProjectContext.Locations.AddAsync(location);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var location = await partiesProjectContext.Locations.FirstOrDefaultAsync(x => x.Id == id); ;
            if (location == null)
            {
                return NotFound();
            }
            partiesProjectContext.Locations.Remove(location);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
