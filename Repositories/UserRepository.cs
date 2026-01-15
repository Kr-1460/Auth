using Domain.Abstraction;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbcontext;

    public UserRepository(AppDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public async Task AddUserAsync(User user, CancellationToken token)
    {
        await _dbcontext.AddAsync(user,token);
        await _dbcontext.SaveChangesAsync(token);
    }

    public async Task DeleteUserAsync(User user, CancellationToken token)
    {
         _dbcontext.Users.Remove(user);
        await _dbcontext.SaveChangesAsync(token);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken token)
    {
       return await _dbcontext.Users.ToListAsync(token);
    }

    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken token)
    {
        var user = await _dbcontext.Users.FirstOrDefaultAsync(u => u.Email == email, token);
        return user;
    }

    public async Task<User?> GetUserByidAsync(Guid id, CancellationToken token)
    {
        var user = await _dbcontext.Users.FirstOrDefaultAsync(u => u.Id == id, token);
        return user;
    }
}
