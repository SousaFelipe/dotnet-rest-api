namespace Api.Domain.ValueObjects.User;


public record UserUpdate(
    string? Name,
    string? Surname,
    string? Email,
    string? PhoneNumber,
    DateOnly? BirthDate) { }
