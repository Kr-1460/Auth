using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public interface IRep
    {
        public Task<List<UserEntity>> GetAllUsersAsync(CancellationToken token);
        public Task AddUserAsync(UserEntity user, CancellationToken token);
        public Task SaveChangesAsync(CancellationToken token);
        public Task<UserEntity> GetUserByidAsync(Guid id, CancellationToken token);
        public Task<UserEntity> GetUserByEmailAsync(string email,CancellationToken token);
        public Task<bool> DeleteUserAsync(Guid id,CancellationToken token);        
    }
}
