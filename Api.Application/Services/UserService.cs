using Api.Domain.Entities;
using Api.Application.Exceptions;
using Api.Application.Mappings;
using Api.Domain.Contracts.Repositories;
using Api.Domain.Contracts.Services;
using Api.Domain.ValueObjects.User;


namespace Api.Application.Services;


public class UserService(IUserRepository userRepository) : IUserService
{
    private IUserRepository UserRepository { get; init; } = userRepository;


    public async Task<User> CreateUser(UserCreate userCreate)
    {
        if (userCreate == null)
        {
            throw new InvalidRequestException();
        }

        var userWithSameEmail = await UserRepository.FindBy("Email", userCreate.Email);
        if (userWithSameEmail != null)
        {
            throw new UserEmailAlreadyExistsException(userCreate.Email);
        }

        var user = UserMapper.ToEntity(userCreate);
        var createdUser = await UserRepository.Create(user) ?? throw new RecordCreateException();

        return createdUser;
    }


    public int CountUsers()
    {
        return UserRepository.Count();
    }


    public async Task<User?> FindUser(string column, object value)
    {
        if (value == null)
        {
            throw new InvalidRequestException();
        }

        var foundUser = await UserRepository.FindBy(column, value)
            ?? throw new RecordNotFoundException();

        return foundUser;
    }


    public IEnumerable<User> ReadPagedUsers(int page, int limit)
    {
        if (page <= 0 || limit <= 0)
        {
            throw new InvalidRequestException();
        }

        var safeLimit = (limit > 100) ? 100 : limit;
        var users = UserRepository.Read(page, safeLimit);

        if (users.Count == 0)
        {
            throw new RecordNotFoundException();
        }

        return users;
    }


    public async Task<User> UpdateUser(long userId, UserUpdate userUpdate)
    {
        if (userId <= 0 || userUpdate == null)
        {
            throw new InvalidRequestException();
        }

        var user = await UserRepository.FindBy("Id", userId)
            ?? throw new RecordNotFoundException();

        user.Name = userUpdate.Name ?? user.Name;
        user.Surname = userUpdate.Surname ?? user.Surname;
        user.PhoneNumber = userUpdate.PhoneNumber ?? user.PhoneNumber;
        user.BirthDate = userUpdate.BirthDate?.ToDateTime(new TimeOnly(0, 0, 0, 0)) ?? user.BirthDate;

        User? updatedUser = await UserRepository.Update(userId, user)
            ?? throw new RecordUpdateException();

        return updatedUser;
    }


    public async Task DeleteUser(long userId)
    {
        if (userId <= 0)
        {
            throw new InvalidRequestException();
        }

        var userFound = await UserRepository.FindBy("Id", userId)
            ?? throw new RecordNotFoundException();

        var userHasBeenRemoved = await UserRepository.Delete(userFound);
        if (!userHasBeenRemoved)
        {
            throw new RecordDeleteException();
        }
    }
}
