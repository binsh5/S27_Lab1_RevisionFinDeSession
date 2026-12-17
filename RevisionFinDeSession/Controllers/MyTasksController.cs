using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t => t.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name");
            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Projects = new SelectList(_context.Projects, "Id", "Name", tache.ProjectId);
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // GET: Taches/Complete/5
        public async Task<IActionResult> Complete(int id)
        {
            MyTask? tache = await _context.MyTasks.FindAsync(id);

            if (tache == null)
            {
                return NotFound();
            }

            tache.CompletionDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Json(new { completionDate = tache.CompletionDate });
        }


        // GET: Taches/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            MyTask? tache = await _context.MyTasks.FindAsync(id);

            if (tache == null)
            {
                return NotFound();
            }

            _context.MyTasks.Remove(tache);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
