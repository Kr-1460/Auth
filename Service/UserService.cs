using Auth.Contracts.DTOs;
using AutoMapper;
using Domain.Abstraction;
using Domain.Entities;
using Service.DTOs;
using Service.PasswordHasher;
using System.ComponentModel.DataAnnotations;

namespace Service;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IJWTTokenHandler _jwttoken;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repository, JWTTokenHandler jwttoken, IPasswordHasher passwordHasher, IMapper mapper)
    {
        _repository = repository;
        _jwttoken = jwttoken;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<UserWithTokenDTO> AddUserAsync(CreateUserDTO createUser, CancellationToken token)
    {
        var newUser = new User
        {
            Id = new Guid(),
            Name = createUser.Name,
            Email = createUser.Email,
            Role = Enum.Parse<UserRole>(createUser.Role, true),
            Password = _passwordHasher.Generate(createUser.Password)
        };
        var jwttoken = _jwttoken.GenerateToken(newUser);
        if (jwttoken is null) { return null; }
        await _repository.AddUserAsync(newUser, token);
        var user = _mapper.Map<GetUserDTO>(newUser);
        return new UserWithTokenDTO
        {
            User=user,
            Token=jwttoken
        };
    }

    public async Task DeleteUserAsync(Guid id, CancellationToken token)
    {
        var user = await _repository.GetUserByidAsync(id, token);
        if (user is null) { throw new ValidationException("user isn't exist"); }
        await _repository.DeleteUserAsync(user, token);
    }

    public async Task<IEnumerable<GetUserDTO>> GetAllUsersAsync(string? role, CancellationToken token)
    {
        var users = await _repository.GetAllUsersAsync(token);
        return users.Select(u => _mapper.Map<GetUserDTO>(u) ).ToList();
    }

    public async Task<GetUserDTO> GetUserByIdAsync(Guid id, CancellationToken token)
    {
        var user = await _repository.GetUserByidAsync(id, token);
        if (user is null)
        {
            throw new KeyNotFoundException();
        }
        return _mapper.Map<GetUserDTO>(user);
    }

    public async Task<string?> LogInAsync(LogInDTO logUser, CancellationToken token)
    {
        var user = await _repository.GetUserByEmailAsync(logUser.Email, token);
        if (user is null) { throw new ValidationException("user isn't exist"); }
        string accesstoken = string.Empty;
        var isHashed = _passwordHasher.Verify(logUser.Password, user.Password);
        if (isHashed)
        {
            accesstoken = _jwttoken.GenerateToken(user);
        }
        return accesstoken;
    }

    public async Task<GetUserDTO> UpdateUserAsync(string role, Guid id, UpdateUserDTO updateUser, CancellationToken token)
    {
        var priviousUser = await _repository.GetUserByidAsync(id, token);
        if (priviousUser is null) { throw new ValidationException("user isn't exist"); }
        priviousUser.Name = updateUser.Name;
        priviousUser.Email = updateUser.Email;
        return _mapper.Map<GetUserDTO>(priviousUser);
    }
}
