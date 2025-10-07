using Microsoft.AspNetCore.Mvc;
using Database_mini_stack.Data;
using Database_mini_stack.Models;

namespace Database_mini_stack.Controllers
{
    public class FormController : Controller
    {
        private readonly AppDbContext _context;

        public FormController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Submit(FormSubmission submission)
        {
            if (!ModelState.IsValid)
                return View("Index", submission);

            submission.CreatedAt = DateTime.UtcNow;

            _context.FormSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            ViewBag.Message = "Form submitted successfully!";
            return View("Index");
        }
    }
}
