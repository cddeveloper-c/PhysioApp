using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PhysioApp.Models;

public class Visit
{
    public static readonly string[] ComplaintOptions = ["Low Back Pain", "Neck / Cervical Pain", "Shoulder Pain", "Knee Pain", "Sciatica / Leg Pain", "Spinal Pain", "Post-operative Rehab", "Sports Injury", "Vertigo / Balance Issue"];
    public static readonly string[] TreatmentOptions = ["Manual Therapy", "Physiotherapy with Modalities", "Dry Needling", "Cupping Therapy", "Spinal / Whole Body Alignment", "Therapeutic Exercises", "Postural Correction", "Ergonomic Advice"];

    public int Id { get; set; }
    public int PatientId { get; set; }
    public string FormType { get; set; } = "Assessment";   // or "Prescription"
    public bool IsRx => FormType == "Prescription";
    public Patient? Patient { get; set; }
    [Display(Name = "Date")] public DateOnly VisitDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Required, Range(0, 120)] public int? Age { get; set; }
    [Range(30, 250), Precision(5, 1), Display(Name = "Height (cm)")] public decimal? HeightCm { get; set; }
    [Range(1, 300), Precision(5, 1), Display(Name = "Weight (kg)")] public decimal? WeightKg { get; set; }

    public List<string> Complaints { get; set; } = [];
    public string? OtherComplaint { get; set; }
    public string? History { get; set; }
    public string? Findings { get; set; }
    public string? Diagnosis { get; set; }
    public List<string> Treatments { get; set; } = [];
    public string? OtherTreatment { get; set; }
    public List<string?> Prescription { get; set; } = [];
    public string? HomeExercise { get; set; }
    public string? Advice { get; set; }
    public string? PainMarks { get; set; }          // JSON: [[x,y],...]
    [Range(0, 10)] public int? PainScale { get; set; }
    public string? FunctionalGoals { get; set; }

    [Range(1, 200)] public int? ReviewSessions { get; set; }
    [Range(1, 104)] public int? ReviewWeeks { get; set; }
    [Range(1, 365)] public int? FollowUpDays { get; set; }
    public bool OncePerWeek { get; set; }
    public bool AsAdvised { get; set; }
    public DateOnly? NextVisitDate { get; set; }

    // Calculated, not stored
    public decimal? Bmi => HeightCm > 0 && WeightKg > 0
        ? Math.Round(WeightKg.Value / (HeightCm.Value / 100 * (HeightCm.Value / 100)), 1) : null;

    // Priority: days, then weeks, then once per week
    public DateOnly? SuggestedNextVisit()
    {
        var days = FollowUpDays ?? ReviewWeeks * 7 ?? (OncePerWeek ? 7 : null);
        return days is null ? null : VisitDate.AddDays(days.Value);
    }
}
