using System.ComponentModel.DataAnnotations;

namespace UserApi.Dtos.UserDtos;

public class UpdateUserDto
{
    private string _firstname = string.Empty;
    private string _lastname = string.Empty;

    [Required(ErrorMessage = "Le prénom est requis.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 50 caractères.")]
    public string Firstname
    {
        get => _firstname;
        set => _firstname = value?.Trim() ?? string.Empty;
    }

    [Required(ErrorMessage = "Le nom est requis.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères.")]
    public string Lastname
    {
        get => _lastname;
        set => _lastname = value?.Trim() ?? string.Empty;
    }
}