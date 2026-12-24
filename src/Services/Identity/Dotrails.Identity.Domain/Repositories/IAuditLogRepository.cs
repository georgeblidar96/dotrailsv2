using Dotrails.Identity.Domain.Entities;

namespace Dotrails.Identity.Domain.Repositories;

public interface IAuditLogRepository
{
    void Add(AuditLog auditLog);
}