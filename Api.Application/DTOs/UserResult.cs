namespace Api.Application.DTOs;


public class UserResult(
    long id,
    string name,
    string surname,
    string email,
    string phoneNumber,
    DateTime birthDate)
{
    public long Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
    public string Email { get; set; } = email;
    public string PhoneNumber { get; set; } = phoneNumber;
    public DateOnly BirthDate { get; set; } = DateOnly.FromDateTime(birthDate);
}
