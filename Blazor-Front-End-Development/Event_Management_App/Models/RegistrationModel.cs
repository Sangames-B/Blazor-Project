using System.ComponentModel.DataAnnotations;

public class RegistrationModel
{
    [Required, StringLength(100)]
    public string Name { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    [Phone]
    public string Phone { get; set; }

    [Required]
    public bool AcceptTerms { get; set; }
    
    public int EventId { get; set; }
}