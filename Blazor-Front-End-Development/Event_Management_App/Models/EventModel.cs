using System.ComponentModel.DataAnnotations;

public class EventModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string EventTitle { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required, StringLength(100)]
    public string Location { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [Range(1, 1000)]
    public int Capacity { get; set; }
}