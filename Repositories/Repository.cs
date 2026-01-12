using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class Repository : IRep
    {
        private readonly UserDbContext _dbcontext;
        public Repository(UserDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task AddUserAsync(UserEntity user, CancellationToken token)
        {
            await _dbcontext.AddAsync(user);
        }

        public async Task<bool> DeleteUserAsync(Guid id, CancellationToken token)
        {
            var user= await _dbcontext.users.FindAsync(id);
            if ( user!=null)
            {
                 _dbcontext.users.Remove(user);
                return true;
            }
            return false;
            
        }

        public async Task<List<UserEntity>> GetAllUsersAsync(CancellationToken token)
        {
           return await _dbcontext.users.ToListAsync();
        }

        public async Task<UserEntity> GetUserByEmailAsync(string _email, CancellationToken token)
        {
            var user = await _dbcontext.users.FirstOrDefaultAsync(u => u.email == _email);
            if (user == null)
            {
                return null;
            }
            return user;

        }

        public async Task<UserEntity> GetUserByidAsync(Guid _id, CancellationToken token)
        {
            var user = await _dbcontext.users.FirstOrDefaultAsync(u=>u.id==_id);
            if (user == null)
            {
                return null;
            }
            return user;
        }

        public async Task SaveChangesAsync(CancellationToken token)
        {
            await _dbcontext.SaveChangesAsync(token);
        }

        
    }
}
