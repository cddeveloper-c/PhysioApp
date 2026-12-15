using PhysioApp.Models;

namespace PhysioApp.Data;

// In-memory test data: changes are lost when the app stops.
public static class SampleData
{
    public static readonly List<Patient> Patients =
    [
        new() { Id = 1, Name = "Sample Patient A", Gender = "Male",   ContactNo = "9000000001", Address = "Durgapur", Occupation = "Teacher" },
        new() { Id = 2, Name = "Sample Patient B", Gender = "Female", ContactNo = "9000000002", Address = "Raniganj", Occupation = "Homemaker" },
        new() { Id = 3, Name = "Sample Patient C", Gender = "Male",   ContactNo = "9000000003", Address = "Asansol",  Occupation = "Student" }
    ];

    public static readonly List<Visit> Visits =
    [
        new() { Id = 1, PatientId = 1, Age = 42, VisitDate = new(2026, 12, 1), FormType = "Assessment",
                History = "Back pain for two weeks", Findings = "Restricted forward bending", Diagnosis = "Mechanical low back pain",
                Treatments = ["Manual Therapy", "Therapeutic Exercises"], HomeExercise = "Core strengthening",
                Advice = "Avoid long sitting", PainMarks = "[[300,180]]", PainScale = 6, FunctionalGoals = "Sit for one hour",
                ReviewSessions = 5, ReviewWeeks = 1, NextVisitDate = new(2026, 12, 8) },
        new() { Id = 2, PatientId = 1, Age = 42, VisitDate = new(2026, 12, 8), FormType = "Assessment",
                Diagnosis = "Low back pain, improving", Treatments = ["Postural Correction"], PainScale = 3,
                ReviewWeeks = 2, NextVisitDate = new(2026, 12, 22) },
        new() { Id = 3, PatientId = 2, Age = 55, VisitDate = new(2026, 12, 5), FormType = "Prescription",
                HeightCm = 158, WeightKg = 68, Complaints = ["Knee Pain"], Findings = "Pain on climbing stairs",
                Diagnosis = "Knee osteoarthritis", Prescription = ["Quadriceps sets", "Straight leg raise"],
                Advice = "Avoid floor sitting", PainMarks = "[[82,315]]",
                FollowUpDays = 14, NextVisitDate = new(2026, 12, 19) },
        new() { Id = 4, PatientId = 3, Age = 21, VisitDate = new(2026, 12, 10), FormType = "Prescription",
                HeightCm = 175, WeightKg = 66, Complaints = ["Sports Injury", "Shoulder Pain"], OtherComplaint = "Stiffness",
                Diagnosis = "Rotator cuff strain", Prescription = ["Pendulum exercise"],
                OncePerWeek = true, NextVisitDate = new(2026, 12, 17) }
    ];

    static SampleData()
    {
        foreach (var v in Visits) v.Patient = Patients.First(p => p.Id == v.PatientId);
    }

    public static void SavePatient(Patient p)
    {
        if (p.Id == 0) p.Id = Patients.Select(x => x.Id).DefaultIfEmpty().Max() + 1;
        else Patients.RemoveAll(x => x.Id == p.Id);
        Patients.Add(p);
        foreach (var v in Visits.Where(v => v.PatientId == p.Id)) v.Patient = p;
    }
}
