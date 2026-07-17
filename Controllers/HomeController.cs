using System.Diagnostics;
using EmerisStudentManagement_IceTask1_Prog7312.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmerisStudentManagement_IceTask1_Prog7312.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StudentRepository _studentRepository;

        public HomeController(ILogger<HomeController> logger, StudentRepository studentRepository)
        {
            _logger = logger;
            _studentRepository = studentRepository;
        }

        public IActionResult Index()
        {
            return View(CreateViewModel());
        }

        // Adds a student to the end of the custom list.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(StudentManagerViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", CreateViewModel(model, "Please correct the form errors."));
            if (_studentRepository.StudentNumberExists(model.NewStudent.StudentNumber))
                return View("Index", CreateViewModel(model, "That student number already exists."));

            _studentRepository.Add(model.NewStudent);
            return RedirectToAction(nameof(Index));
        }

        // Inserts a student at the requested zero-based position.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Insert(StudentManagerViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", CreateViewModel(model, "Please correct the form errors."));
            if (model.InsertPosition is null || model.InsertPosition < 0 || model.InsertPosition > _studentRepository.Students.Count)
                return View("Index", CreateViewModel(model, $"Insert position must be between 0 and {_studentRepository.Students.Count}."));
            if (_studentRepository.StudentNumberExists(model.NewStudent.StudentNumber))
                return View("Index", CreateViewModel(model, "That student number already exists."));

            _studentRepository.Insert(model.InsertPosition.Value, model.NewStudent);
            return RedirectToAction(nameof(Index));
        }

        // Searches the custom list for one exact student number.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Search(string searchStudentNumber)
        {
            StudentManagerViewModel model = CreateViewModel();
            model.SearchStudentNumber = searchStudentNumber;
            model.SearchResult = _studentRepository.Search(searchStudentNumber ?? string.Empty);
            model.Message = model.SearchResult is null ? "No student was found with that number." : "Student found.";
            return View("Index", model);
        }

        // Removes a student from the custom list by student number.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(string studentNumber)
        {
            TempData["Message"] = _studentRepository.Remove(studentNumber)
                ? "Student removed successfully."
                : "No student was found with that number.";
            return RedirectToAction(nameof(Index));
        }

        // Sorts the custom list by surname and then first name.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sort()
        {
            _studentRepository.SortByName();
            TempData["Message"] = "Students sorted alphabetically by name.";
            return RedirectToAction(nameof(Index));
        }

        // Builds the view model while preserving form values and messages when needed.
        private StudentManagerViewModel CreateViewModel(StudentManagerViewModel? existing = null, string? message = null) => new()
        {
            NewStudent = existing?.NewStudent ?? new Student(),
            InsertPosition = existing?.InsertPosition,
            SearchStudentNumber = existing?.SearchStudentNumber ?? string.Empty,
            Students = _studentRepository.Students,
            Message = message ?? existing?.Message ?? TempData["Message"]?.ToString()
        };

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
