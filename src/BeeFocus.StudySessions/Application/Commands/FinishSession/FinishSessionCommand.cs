using BeeFocus.Shared.Kernel;
using MediatR;

namespace BeeFocus.StudySessions.Application.Commands.FinishSession;

public class FinishSessionCommand : IRequest<Result<bool>>
{
    public Guid SessionId { get; set; }
    public Guid UserId { get; set; }
    
    public DateTime EndTime { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }  // Kullanıcı bitirirken not ekleyebilir
}