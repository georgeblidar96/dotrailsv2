using Dotrails.BuildingBlocks.Domain;
using Dotrails.Identity.Domain.Entities;

namespace Dotrails.Identity.Domain.Repositories;

public interface IStaffProfileRepository : IRepository<StaffProfile, Guid>
{
    Task<bool> ExistsByEmployeeNumberAsync(
        string employeeNumber,
        CancellationToken cancellationToken = default);
}