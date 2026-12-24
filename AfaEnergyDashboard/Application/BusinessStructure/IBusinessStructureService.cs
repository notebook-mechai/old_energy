using AfaEnergyDashboard.Application.BusinessStructure;

using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;

using AfaEnergyDashboard.Application.Utilities;

using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;

using Mapster;

using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.BusinessStructure

{

    public interface IBusinessStructureService

    {

        Task<BusinessStructureCreateResponse> BusinessStructureCreate(BusinessStructureCreateCommand request, CancellationToken cancellationToken = default);

        Task<BusinessStructureDeleteResponse> BusinessStructureDelete(BusinessStructureDeleteCommand request, CancellationToken cancellationToken = default);

        Task<FindAllPagingBusinessStructureResponse> FindAllPagingBusinessStructure(FindAllPagingBusinessStructureQuery request, CancellationToken cancellationToken = default);

        Task<FindAllBusinessStructureResponse> FindAllBusinessStructure(FindAllBusinessStructureQuery request, CancellationToken cancellationToken = default);

        Task<FindByIdBusinessStructureResponse> FindByIdBusinessStructure(FindByIdBusinessStructureQuery request, CancellationToken cancellationToken = default);

        Task<FindByNameBusinessStructureResponse> FindByNameBusinessStructure(FindByNameBusinessStructureQuery request, CancellationToken cancellationToken = default);

    }

}
