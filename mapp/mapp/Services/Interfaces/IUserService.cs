using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace mapp.Services.Interfaces;

public interface IUserService
{
    Task<(bool Success, string Error)> RegisterAgenteAsync(RegisterAgenteDto dto);
    Task<(bool Success, string Error)> RegisterEfectorAsync(RegisterEfectorDto dto);
    Task<(bool Success, string Error)> RegisterReferenteAsync(RegisterReferenteDto dto);
    Task<(bool Success, string Error)> RegisterUsmyaAsync(RegisterUsmyaDto dto);
    Task<bool> VerifyUserAsync(VerifyDto verifyDto);
    Task<bool> LoginUserAsync(LoginDto loginDto);
    Task<(bool Success, string Error)> LoginUserDetailedAsync(LoginDto loginDto);
    Task<List<UserListDto>> GetAllUsersAsync();
    Task<UserEntity?> GetUserByEmailAsync(string email);
    Task<UserEntity?> GetUserByIdAsync(int id);
    string GenerateJwtToken(UserEntity user);
    Task<(bool Success, string Error)> AssignRoleAsync(string email, string role);
    Task<bool> DeleteUserByIdAsync(int id);
    Task<(bool Success, string Error)> UpdateProfileAsync(int userId, UpdateProfileDto updateDto, UserRoleEnum userRole);
    UserProfileDto MapToProfileDto(UserEntity user);
    UserListDto MapToListDto(UserEntity user);
}