using Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public interface IUserInterface
    {
        public Task<(string,GetUserDTO)> AddUserAsync(CreateUserDTO createUser,CancellationToken token);
        public Task<List<GetUserDTO>> GetAllUsersAsync(string? role,CancellationToken token);
        public Task<GetUserDTO> GetUserByIdAsync(Guid id,CancellationToken token);
        public Task<string> LogInAsync(LogInDTO logUser,CancellationToken token);
        public Task<bool> DeleteUserAsync(Guid id, CancellationToken token);
        public Task<GetUserDTO> UpdateUserAsync(string role,Guid id, UpdateUserDTO updateUser, CancellationToken token);
    }
}
