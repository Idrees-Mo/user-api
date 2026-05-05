using System.ComponentModel.DataAnnotations;

public class CreateUserDto
{
    [Required]
    [MinLength(2)]
    public string? Name { get; set; }
}