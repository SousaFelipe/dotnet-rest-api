using Api.Domain.Contracts.Base;
using Api.Domain.Entities;
using Api.Domain.ValueObjects.User;


namespace Api.Domain.Contracts.Services;


public interface IUserService : IService
{
    public Task<User> CreateUser(UserCreate userCreate);


    public int CountUsers();


    public Task<User?> FindUser(string column, object value);


    public IEnumerable<User> ReadPagedUsers(int page, int limit);


    public Task<User> UpdateUser(long userId, UserUpdate userUpdate);


    public Task DeleteUser(long userId);
}
