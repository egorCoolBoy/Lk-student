using System.ComponentModel.DataAnnotations;
using ProfileDocksService.Domain.Enums;

namespace ProfileDocksService.Domain.Entities;

public class Profile
{
    [Key]
    public Guid UserId { get; private set; }
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? Patronymic { get; private set; }
    public string? PhoneNumber { get; private set; }
    public DateTime? BirthDate { get; private set; }
    public Gender? Gender { get; private set; }
    public string? Citizenship { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Profile(Guid userId)
    {
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void UpdateProfileInfo(
        string? firstName,
        string? lastName,
        string? patronymic,
        DateTime? birthDate,
        Gender? gender,
        string? citizenship,
        string? phoneNumber)
    {
        if (firstName != null && firstName.Trim().Length < 2)
            throw new ArgumentException("FirstName too short");

        if (lastName != null && lastName.Trim().Length < 2)
            throw new ArgumentException("LastName too short");

        if (birthDate.HasValue && birthDate > DateTime.UtcNow)
            throw new ArgumentException("BirthDate cannot be in the future");
        
        FirstName = string.IsNullOrWhiteSpace(firstName) ? null : firstName.Trim();
        LastName = string.IsNullOrWhiteSpace(lastName) ? null : lastName.Trim();
        Patronymic = string.IsNullOrWhiteSpace(patronymic) ? null : patronymic.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();

        BirthDate = birthDate;
        Gender = gender;
        Citizenship = citizenship;

        UpdatedAt = DateTime.UtcNow;
    }
}