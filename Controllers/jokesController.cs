using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using anithaapp.Data;
using anithaapp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
namespace anithaapp.Controllers
{
    public class jokesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public jokesController(ApplicationDbContext context)
        {
            _context = context;
        }
        //like
        public async Task<IActionResult> Like(string id)
        {
            var joke = await _context.jokes.FindAsync(id);

            if (joke != null)
            {
                joke.likes += 1;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        //search
        public IActionResult ShowSearchForm()
        {
            return View();
        }
        public IActionResult ShowSearchResults(string SearchPhrase)
        {
            var result = _context.jokes
                .Where(j => j.jokesQuesition.Contains(SearchPhrase))
                .ToList();

            return View("Index", result);
        }

        //Myprofile
        [Authorize]
        public IActionResult Profile()
        {
            var UserID =User.FindFirstValue(ClaimTypes.NameIdentifier);
            var UserEmail = User.Identity?.Name ?? "Not logged in";

            ViewBag.UserID = UserID;
            ViewBag.Email = UserEmail;
                
            return View();
        }
        
        // GET: jokes
        public async Task<IActionResult> Index()
        {
            return View(await _context.jokes.ToListAsync());
        }

        // GET: jokes/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.jokes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jokes == null)
            {
                return NotFound();
            }

            // Load comments for this joke and expose to the view
            List<Comment> comments = new List<Comment>();
            try
            {
                // protect against missing Comments table (pending migrations)
                if (await _context.Database.CanConnectAsync())
                {
                    comments = await _context.Comments
                        .Where(c => c.JokeId == id)
                        .OrderByDescending(c => c.DateTime)
                        .ToListAsync();
                }
            }
            catch (Exception)
            {
                // If the Comments table doesn't exist or another DB error occurs,
                // return the details view without comments instead of failing.
                comments = new List<Comment>();
            }

            ViewBag.Comments = comments;

            return View(jokes);
        }

        // POST: jokes/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize] // require login to add comment; remove if you want anonymous comments
        public async Task<IActionResult> AddComment(string jokeId, [Bind("Content")] Comment comment)
        {
            if (string.IsNullOrWhiteSpace(jokeId) || comment == null)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Details), new { id = jokeId });
            }

            // set comment metadata
            comment.JokeId = jokeId;
            comment.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            comment.UserName = User.Identity?.Name ?? "Unknown";
            comment.DateTime = DateTime.Now;

            _context.Comments.Add(comment);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                // If saving fails (for example Comments table not present),
                // handle gracefully and redirect back to Details so the app doesn't crash.
                TempData["CommentError"] = "Could not save comment. Please contact the administrator or try again later.";
                return RedirectToAction(nameof(Details), new { id = jokeId });
            }

            return RedirectToAction(nameof(Details), new { id = jokeId });
        }

        // GET: jokes/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: jokes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,jokesQuesition,jockeAnswer")] jokes jokes)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jokes);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: jokes/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.jokes.FindAsync(id);
            if (jokes == null)
            {
                return NotFound();
            }
            return View(jokes);
        }

        // POST: jokes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,jokesQuesition,jockeAnswer")] jokes jokes)
        {
            if (id != jokes.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jokes);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!jokesExists(jokes.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(jokes);
        }

        // GET: jokes/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jokes = await _context.jokes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jokes == null)
            {
                return NotFound();
            }

            return View(jokes);
        }

        // POST: jokes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var jokes = await _context.jokes.FindAsync(id);
            if (jokes != null)
            {
                _context.jokes.Remove(jokes);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool jokesExists(string id)
        {
            return _context.jokes.Any(e => e.Id == id);
        }
    }
}
