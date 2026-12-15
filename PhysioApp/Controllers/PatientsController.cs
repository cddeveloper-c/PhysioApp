using Microsoft.AspNetCore.Mvc;
using PhysioApp.Data;
using PhysioApp.Models;

namespace PhysioApp.Controllers;

public class PatientsController : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var list = SampleData.Patients.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            list = list.Where(p => p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || p.ContactNo.Contains(q));
        ViewBag.Q = q;
        return View(await Task.FromResult(list.OrderBy(p => p.Name).Take(200).ToList()));
    }

    public IActionResult Edit(int? id) =>
        id == null ? View(new Patient())
        : SampleData.Patients.FirstOrDefault(p => p.Id == id) is { } p ? View(p) : NotFound();

    [HttpPost]
    public IActionResult Edit(Patient patient)
    {
        if (!ModelState.IsValid) return View(patient);
        SampleData.SavePatient(patient);
        return RedirectToAction(nameof(History), new { id = patient.Id });
    }

    public IActionResult History(int id)
    {
        if (SampleData.Patients.FirstOrDefault(p => p.Id == id) is not { } patient) return NotFound();
        ViewBag.Visits = SampleData.Visits.Where(v => v.PatientId == id)
            .OrderByDescending(v => v.VisitDate).ThenByDescending(v => v.Id).ToList();
        return View(patient);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        SampleData.Patients.RemoveAll(p => p.Id == id);
        SampleData.Visits.RemoveAll(v => v.PatientId == id);
        return RedirectToAction(nameof(Index));
    }
}
