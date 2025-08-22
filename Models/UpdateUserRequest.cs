using System.ComponentModel.DataAnnotations;

namespace GenericCrud.Models;

public class UpdateUserRequest
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
