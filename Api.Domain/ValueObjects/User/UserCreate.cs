namespace Api.Domain.ValueObjects.User;


public record UserCreate(
    string Name,
    string Surname,
    string Email,
    string Password,
    string PhoneNumber,
    DateOnly BirthDate) { }
