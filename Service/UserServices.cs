using Entities;
using Service.DTOs;
using Service.PasswordHasher;

namespace Service
{
    public class UserServices:IUserInterface
    {
        private readonly IRep _repository;
        private readonly JWTToken _jwttoken;
        private readonly IHashPasswordInterface _passwordHasher;
        public UserServices(IRep repository, JWTToken jwttoken,IHashPasswordInterface passwordHasher)
        {
            _repository = repository;
            _jwttoken = jwttoken;
            _passwordHasher = passwordHasher;
        }

        public async Task<(string,GetUserDTO)> AddUserAsync(CreateUserDTO createUser, CancellationToken token)
        {
            if (string.IsNullOrEmpty(createUser.name)
                ||(!EmailValidation.isValid(createUser.email))||
                string.IsNullOrEmpty(createUser.password))
            {
                return (null,null);
            }
            var newUser = new UserEntity
            {
                id = new Guid(),
                name = createUser.name,
                email = createUser.email,
                role = createUser.role,
                password = _passwordHasher.Generate(createUser.password)
            };
            var jwttoken = _jwttoken.generateToken(newUser);
            if (jwttoken == null) { return (null,null); }
            await _repository.AddUserAsync(newUser, token);
            await _repository.SaveChangesAsync(token);
            return (jwttoken, new GetUserDTO
            {
                name = newUser.name,
                email = newUser.email,
                role = newUser.role
            });
        }

        public async Task<bool> DeleteUserAsync(Guid id, CancellationToken token)
        {
            var isUserDel =await _repository.DeleteUserAsync(id, token);
            if (isUserDel)
            {
                await _repository.SaveChangesAsync(token);
                return true;
            }
            return false;
        }

        public async Task<List<GetUserDTO>> GetAllUsersAsync(string?role,CancellationToken token)
        {
            var users=await _repository.GetAllUsersAsync(token);
            if (role == "Admin")
            {
                return users.Select(u => new GetUserDTO
                {
                    id = u.id,
                    name = u.name,
                    email = u.email,
                    role=u.role
                }).ToList();
            }
            else
            {
                return users.Select(u => new GetUserDTO()
                {
                    name = u.name,
                    email = u.email,
                    role = u.role
                }).ToList(); 
            }
        }

        public async Task<GetUserDTO> GetUserByIdAsync(Guid id, CancellationToken token)
        {
            var user=await _repository.GetUserByidAsync(id, token);
            if (user==null)
            {
                return null;
            }
            var getUser = new GetUserDTO
            {
                id=user.id,
                name=user.name,
                email = user.email,
                role = user.role
            };
            return getUser;
        }

        public async Task<string?> LogInAsync(LogInDTO logUser, CancellationToken token)
        {
            if (!EmailValidation.isValid(logUser.email)||string.IsNullOrWhiteSpace(logUser.password)) { return null; }
            var user=await _repository.GetUserByEmailAsync(logUser.email,token);
            if (user == null) { return null; }
            string accesstoken = null;
            var isHashed = _passwordHasher.Verify(logUser.password, user.password);
            if (isHashed) {
                accesstoken=_jwttoken.generateToken(user); }
            return accesstoken;
        }

        public async Task<GetUserDTO> UpdateUserAsync(string role,Guid id, UpdateUserDTO updateUser, CancellationToken token)
        {
            var privioususer=await _repository.GetUserByidAsync(id,token);
            if (privioususer == null) { return null; }
            if (!string.IsNullOrWhiteSpace(updateUser.name))
            {
                privioususer.name = updateUser.name;
            }
            if (EmailValidation.isValid(updateUser.email))
            {
                privioususer.email = updateUser.email;
            }
            await _repository.SaveChangesAsync(token);
            if (role=="Admin") {
                return new GetUserDTO {
                    id=privioususer.id,
                    name=privioususer.name,
                    email=privioususer.email,
                    role=privioususer.role
                };
            }
            return new GetUserDTO
            {
                name = privioususer.name,
                email = privioususer.email,
                role = privioususer.role
            };
        }
    }
}
