using System.Data;

namespace Dotrails.BuildingBlocks.Application.CQRS;

public interface IDbConnectionFactory
{
    Task<IDbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}
