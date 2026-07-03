using EOP.Application.Administration.Overview.Models;
using EOP.SharedKernel.Results;

namespace EOP.Application.Administration.Overview;

public interface IAdminOverviewService
{
    Task<Result<AdminOverviewDto>> GetOverviewAsync(CancellationToken cancellationToken = default);
}
