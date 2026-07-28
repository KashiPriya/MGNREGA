using Microsoft.AspNetCore.Mvc;
using MGNREGA.Models;
using MGNREGA.Repositories;

namespace MGNREGA.Controllers
{
    public class EntryController : Controller
    {
        private readonly IEntryRepository _repository;

        public EntryController(IEntryRepository repository)
        {
            _repository = repository;
        }

        // GET /Entry  or /Entry/Index?status=Draft
        public IActionResult Index(string status = "All")
        {
            var all = _repository.GetAll();
            var entries = (string.IsNullOrWhiteSpace(status) || status.Equals("All", StringComparison.OrdinalIgnoreCase)
                            ? all
                            : all.Where(e => string.Equals(e.Status, status, StringComparison.OrdinalIgnoreCase)))
                          .OrderByDescending(e => e.UpdatedAt)
                          .ToList();

            ViewBag.CurrentStatus = string.IsNullOrWhiteSpace(status) ? "All" : status;
            ViewBag.AllForCounts = all;
            return View(entries);
        }

        //// GET /Entry/Create -> brand new wizard, empty model
        //public IActionResult Create()
        //{
        //    var model = new EntryModel1
        //    {
        //        Id = "",
        //        Status = "Draft",
        //        FinancialYear = "2025-2026"
        //    };
        //    return View(model);
        //}

        //// GET /Entry/Edit/{id} -> resume a draft / view existing entry in the wizard
        //public IActionResult Edit(string id)
        //{
        //    var entry = _repository.GetById(id);
        //    if (entry == null) return NotFound();
        //    return View("Create", entry);
        //}

        //// GET /Entry/Details/{id} -> read only summary
        //public IActionResult Details(string id)
        //{
        //    var entry = _repository.GetById(id);
        //    if (entry == null) return NotFound();
        //    return View(entry);
        //}

        //// POST /Entry/SaveProgress
        //// Called by axios after every wizard step (Save Draft / Next / Submit).
        //// Creates the record on the very first call, then progressively
        //// updates the same record on every subsequent call.
        //[HttpPost]
        //public IActionResult SaveProgress([FromBody] SaveProgressRequest request)
        //{
        //    if (request?.Entry == null)
        //    {
        //        return Json(new { success = false, message = "No data received." });
        //    }

        //    var entry = request.Entry;
        //    entry.CurrentStep = request.Step;

        //    if (string.Equals(request.Action, "submit", StringComparison.OrdinalIgnoreCase))
        //    {
        //        entry.Status = "Submitted";
        //    }
        //    else if (string.IsNullOrWhiteSpace(entry.Status))
        //    {
        //        entry.Status = "Draft";
        //    }

        //    var saved = _repository.Save(entry);

        //    return Json(new
        //    {
        //        success = true,
        //        id = saved.Id,
        //        status = saved.Status,
        //        step = saved.CurrentStep,
        //        updatedAt = saved.UpdatedAt.ToString("dd/MM/yyyy, HH:mm:ss")
        //    });
        //}

        //// POST /Entry/Delete/{id}
        //[HttpPost]
        //public IActionResult Delete(string id)
        //{
        //    var ok = _repository.Delete(id);
        //    return Json(new { success = ok });
        //}
    }
}
