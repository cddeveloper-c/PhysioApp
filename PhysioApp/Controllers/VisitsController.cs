using Microsoft.AspNetCore.Mvc;
using PhysioApp.Data;
using PhysioApp.Models;

namespace PhysioApp.Controllers;

public class VisitsController : Controller
{
    [NonAction]
    public List<Visit> Search(string? q)
    {
        IEnumerable<Visit> query = SampleData.Visits;
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(v => v.Patient!.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                                  || v.Patient.ContactNo.Contains(q));
        return query.OrderByDescending(v => v.VisitDate).ThenByDescending(v => v.Id).ToList();
    }

    public IActionResult Index(string? q, DateOnly? date)
    {
        ViewBag.Q = q;
        ViewBag.Date = date?.ToString("yyyy-MM-dd");
        return View(Search(q).Where(v => date == null || v.VisitDate == date).ToList());
    }

    public IActionResult Form(int? id, int? patientId, string? type)
    {
        if (id != null) return Find(id.Value) is { } found ? View(found) : NotFound();
        var visit = new Visit { Patient = new Patient(), FormType = type == "Prescription" ? type : "Assessment" };
        if (SampleData.Patients.FirstOrDefault(p => p.Id == patientId) is { } p)
            (visit.Patient, visit.PatientId) = (p, p.Id);
        return View(visit);
    }

    [HttpPost]
    public IActionResult Save(Visit visit)
    {
        if (!ModelState.IsValid) return View("Form", visit);
        visit.Patient!.Id = visit.PatientId;
        SampleData.SavePatient(visit.Patient);
        visit.PatientId = visit.Patient.Id;
        visit.Prescription = visit.Prescription.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        visit.NextVisitDate ??= visit.SuggestedNextVisit();
        if (visit.Id == 0) visit.Id = SampleData.Visits.Select(v => v.Id).DefaultIfEmpty().Max() + 1;
        else SampleData.Visits.RemoveAll(v => v.Id == visit.Id);
        SampleData.Visits.Add(visit);
        return RedirectToAction(nameof(Details), new { id = visit.Id });
    }

    public IActionResult Details(int id) => Find(id) is { } v ? View(v) : NotFound();

    [HttpPost]
    public IActionResult Delete(int id)
    {
        SampleData.Visits.RemoveAll(v => v.Id == id);
        return RedirectToAction(nameof(Index));
    }

    private static Visit? Find(int id) => SampleData.Visits.FirstOrDefault(v => v.Id == id);
}
