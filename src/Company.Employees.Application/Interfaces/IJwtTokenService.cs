using Company.Employees.Domain.Enums;

namespace Company.Employees.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, RoleLevel roleLevel);
}

