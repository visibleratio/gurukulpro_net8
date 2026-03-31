using GurukulPro.Application.Common;
using GurukulPro.Application.DTOs;

namespace GurukulPro.Application.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<LoginResponse>> LoginAsync(LoginRequest request);
    Task<ServiceResult<LoginResponse>> RegisterSchoolAsync(RegisterSchoolRequest request);
    Task<ServiceResult<LoginResponse>> RefreshTokenAsync(string refreshToken);
}
