namespace App.Application.Interfaces.Services;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserEmail { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
}
