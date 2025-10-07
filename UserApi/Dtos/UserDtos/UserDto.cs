using System.ComponentModel.DataAnnotations;

namespace UserApi.Dtos.UserDtos;
public class UserDto
{
    public Guid Id { get; set; } 

    public string Firstname { get; set; } = string.Empty;

    public string Lastname { get; set; } = string.Empty;
}