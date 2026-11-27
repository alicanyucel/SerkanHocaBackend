using SerkanHocaPlus.Application.Features.Auth.Login;
using SerkanHocaPlus.Domain.Entities;

namespace SerkanHocaPlus.Application.Services
{
    public interface IJwtProvider
    {
        Task<LoginCommandResponse> CreateToken(AppUser user);
    }
}
