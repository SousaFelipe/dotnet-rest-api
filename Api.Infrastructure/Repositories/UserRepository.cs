using NHibernate;
using Api.Domain.Entities;
using Api.Domain.Contracts.Repositories;


namespace Api.Infrastructure.Repositories;


public class UserRepository(ISession session)
    : RepositoryBase<User>(session), IUserRepository { }
