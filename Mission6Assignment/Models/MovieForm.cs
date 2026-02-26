using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6Assignment.Models;

// model for the movies table in the database
public class MovieForm
{
    [Key]
    [Required]
    public int MovieId { get; set; }
    
    // link this field as a foreign key. this relates to the Category.cs model
    [ForeignKey("CategoryId")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; } 
    
    [Required(ErrorMessage = "Sorry, you need to add a Title")]
    public string Title { get; set; }
    
    // error handling so that the user has to enter a year after 1888 - 9999 used to make sure that the program doesn't break in the future
    [Required]
    [Range(1888, 9999, ErrorMessage = "Please enter a valid year (1888 or later)")]
    public int Year  { get; set; }
    
    public string? Director { get; set; }
    
    public string? Rating { get; set; }
    
    [Required]
    public bool Edited { get; set; }
    
    public bool? LentTo { get; set; }
    
    [Required]
    public bool CopiedToPlex { get; set; }
    
    [StringLength(250)]
    public string? Notes { get; set; }
}