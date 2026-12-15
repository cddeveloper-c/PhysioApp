using System.ComponentModel.DataAnnotations;

namespace PhysioApp.Models;

public class Patient
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required] public string Gender { get; set; } = "";
    [Required, Display(Name = "Contact No."), RegularExpression(@"^[0-9+ \-]{10,15}$", ErrorMessage = "Enter 10 to 15 digits.")]
    public string ContactNo { get; set; } = "";
    [StringLength(250)] public string? Address { get; set; }
    [StringLength(100)] public string? Occupation { get; set; }
}
