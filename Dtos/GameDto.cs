using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Dtos;

public class GameDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public decimal CostPrice { get; set; }

    public required string OwnerId { get; set; }
    }

public class CreateGameDto
{
    [Required]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
    

    public string Name { get; set; } = string.Empty;

    [Required]
   
    public DateOnly ReleaseDate { get; set; }

    [Required]
    
    public decimal CostPrice { get; set; }
}

public class UpdateGameDto
{
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
    [Required]
    public string Name { get; set; } = string.Empty;


   [Required] public DateOnly ReleaseDate { get; set; }

  
    [Required]
    public decimal CostPrice { get; set; }
}


public class PatchGameDto
{
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
    public string ?Name { get; set; }

    public DateOnly ?ReleaseDate { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "CostPrice must be a positive value.")]
    public decimal ?CostPrice { get; set; }
}
