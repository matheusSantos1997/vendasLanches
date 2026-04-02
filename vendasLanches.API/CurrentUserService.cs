using System.Security.Claims;
using vendasLanches.Infrastructure.Data.Interfaces;

namespace vendasLanches.API
{
    public class CurrentUserService(
        IHttpContextAccessor httpContextAccessor
    ) : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        public string? Name => _httpContextAccessor.HttpContext?.User?.FindFirstValue("name");
    }
}