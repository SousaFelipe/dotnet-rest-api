using Api.Application.DTOs;
using Api.Domain.Entities;
using Api.Domain.ValueObjects.User;


namespace Api.Application.Mappings;


public static class UserMapper
{
    public static UserResult? ToResult(User? entity)
    {
        if (entity == null)
        {
            return null;
        }

        return new UserResult(
            entity.Id,
            entity.Name,
            entity.Surname,
            entity.Email,
            entity.PhoneNumber,
            entity.BirthDate
        );
    }


    public static User ToEntity(UserCreate valueObject)
    {
        var entity = new User
        {
            Name = valueObject.Name,
            Surname = valueObject.Surname,
            Email = valueObject.Email,
            PhoneNumber = valueObject.PhoneNumber,
            BirthDate = valueObject.BirthDate.ToDateTime(new TimeOnly(0, 0, 0))
        };
        entity.SetPassword(valueObject.Password);
        return entity;
    }
}
