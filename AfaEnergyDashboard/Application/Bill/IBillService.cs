using AfaEnergyDashboard.Application.Bill.ViewModels;
using AfaEnergyDashboard.Application.Bill;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AfaEnergyDashboard.Application.Bill
{
    public interface IBillService
    {
        Task<BillCreateResponse> BillCreate(BillCreateCommand request, CancellationToken cancellationToken = default);
        Task<BillFileDeleteResponse> BillFileDelete(BillFileDeleteCommand request, CancellationToken cancellationToken = default);
        Task<BillDeleteResponse> BillDelete(BillDeleteCommand request, CancellationToken cancellationToken = default);
        Task<BillDatesImportFromExcelResponse> BillDatesImportFromExcel(BillDatesImportFromExcelCommand request, CancellationToken cancellationToken = default);
        Task<BillImportFromExcelResponse> BillImportFromExcel(BillImportFromExcelCommand request, CancellationToken cancellationToken = default);
        Task<BillValuesImportFromExcelResponse> BillValuesImportFromExcel(BillValuesImportFromExcelCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingBillResponse> FindAllPagingBill(FindAllPagingBillQuery request, CancellationToken cancellationToken = default);
        Task<FindAllBillResponse> FindAllBill(FindAllBillQuery request, CancellationToken cancellationToken = default);
        Task<FindBillInfoResponse> FindBillInfo(FindBillInfoQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdBillResponse> FindByIdBill(FindByIdBillQuery request, CancellationToken cancellationToken = default);
        Task<FindBillDependenciesResponse> FindBillDependencies(FindBillDependenciesQuery request, CancellationToken cancellationToken = default);
        Task<FindBillFileResponse> FindBillFile(FindBillFileQuery request, CancellationToken cancellationToken = default);
    }
}
