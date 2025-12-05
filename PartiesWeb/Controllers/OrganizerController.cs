using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartiesData;
using PartiesData.Entities;

namespace PartiesWeb.Controllers
{
    public class OrganizerController : Controller
    {
        private readonly PartiesProjectContext partiesProjectContext;
        public OrganizerController(PartiesProjectContext PartiesProjectContext)
        {
            partiesProjectContext = PartiesProjectContext;
        }
        public async Task<IActionResult> Index()
        {
            var organizers = await partiesProjectContext.Organizers.ToListAsync();
            return View(organizers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Organizer organizer)
        {
            await partiesProjectContext.Organizers.AddAsync(organizer);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var organizer = await partiesProjectContext.Organizers.FirstOrDefaultAsync(x => x.Id == id); ;
            if (organizer == null)
            {
                return NotFound();
            }
            partiesProjectContext.Organizers.Remove(organizer);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var organizer = await partiesProjectContext.Organizers.FindAsync(id);
            if (organizer == null)
            {
                return NotFound();
            }
            return View(organizer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Organizer organizer)
        {
            partiesProjectContext.Update(organizer);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        
    }
}
