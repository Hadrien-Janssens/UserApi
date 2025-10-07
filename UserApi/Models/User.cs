using System.ComponentModel.DataAnnotations;

namespace UserApi.Models;

public class User
{
    [Key]   
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    private string _firstname = string.Empty;
    private string _lastname = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Firstname
    {
        get => _firstname;
        set => _firstname = value?.Trim() ?? string.Empty;
    }

    [Required]
    [MaxLength(50)]
    public string Lastname
    {
        get => _lastname;
        set => _lastname = value?.Trim() ?? string.Empty;
    }

}
