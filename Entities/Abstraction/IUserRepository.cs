using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Abstraction;

public interface IUserRepository
{
    public Task<IEnumerable<User>> GetAllUsersAsync(CancellationToken token);
    public Task AddUserAsync(User user, CancellationToken token);
    public Task<User> GetUserByidAsync(Guid id, CancellationToken token);
    public Task<User> GetUserByEmailAsync(string email, CancellationToken token);
    public Task DeleteUserAsync(User user, CancellationToken token);        
}
