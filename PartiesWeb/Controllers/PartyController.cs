using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PartiesData;
using PartiesData.Entities;

namespace PartiesWeb.Controllers
{
    public class PartyController : Controller
    {
        private readonly PartiesProjectContext partiesProjectContext;
        public PartyController(PartiesProjectContext PartiesProjectContext)
        {
            partiesProjectContext = PartiesProjectContext;
        }
        public async Task<IActionResult> Index()
        {
            var parties = await partiesProjectContext.Parties
                .Include(x => x.Organizer)
                .Include(x => x.Location)
                .ToListAsync();
            return View(parties);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Locations = new SelectList(partiesProjectContext.Locations, "Id", "Name");
            ViewBag.Organizers = new SelectList(partiesProjectContext.Organizers, "Id", "Name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Party party)
        {
            await partiesProjectContext.Parties.AddAsync(party);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var party = await partiesProjectContext.Parties.FirstOrDefaultAsync(x => x.Id == id); 
            if (party == null)
            {
                return NotFound();
            }
            partiesProjectContext.Parties.Remove(party);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            ViewBag.Locations = new SelectList(partiesProjectContext.Locations, "Id", "Name");
            ViewBag.Organizers = new SelectList(partiesProjectContext.Organizers, "Id", "Name");
            var organizer = await partiesProjectContext.Parties.FindAsync(id);
            if (organizer == null)
            {
                return NotFound();
            }
            return View(organizer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Party party)
        {
            partiesProjectContext.Parties.Update(party);
            await partiesProjectContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        
    }
}
