using FinanceTracker.Api.Core.DTOs;
using FinanceTracker.Api.Core.Interfaces;
using FinanceTracker.Api.Core.Models;

namespace FinanceTracker.Api.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        var user = new User { Name = dto.Name, Email = dto.Email };
        var createdUser = await _userRepository.CreateAsync(user);
        
        return new UserDto { Id = createdUser.Id, Name = createdUser.Name, Email = createdUser.Email };
    }

    public async Task<UserDto?> GetUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;
        
        return new UserDto { Id = user.Id, Name = user.Name, Email = user.Email };
    }
}
