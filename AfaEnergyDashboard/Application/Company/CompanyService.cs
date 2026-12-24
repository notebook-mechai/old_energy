using AfaEnergyDashboard.Application.Company.ViewModels;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Company
{

public class CompanyCreateCommand
{
        public CompanyViewModel Model { get; set; }
    }

public class CompanyCreateResponse
    {
        public Result<CompanyViewModel> Result { get; set; }
    }

public class CompanyDeleteCommand
{
        public long Id { get; set; }
    }

public class CompanyDeleteResponse
    {
        public Result<CompanyViewModel> Result { get; set; }
    }

public class FindAllCompanyQuery
{
        public string UserId { get; set; }
    }

public class FindAllCompanyResponse
    {
        public Result<List<CompanyViewModel>> Company { get; set; }
    }

public class FindAllPagingCompanyQuery
{
        public string search { get; set; }
    }

public class FindAllPagingCompanyResponse
    {
        public Result<List<CompanyViewModel>> Company { get; set; }
        public int Total { get; set; }
    }

public class FindByIdCompanyQuery
{
        public long Id { get; set; }
    }

public class FindByIdCompanyResponse
    {
        public CompanyViewModel CompanyResult { get; set; }
    }

    public class CompanyService : ICompanyService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public CompanyService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<CompanyCreateResponse> CompanyCreate(CompanyCreateCommand request, CancellationToken cancellationToken = default)
            => new CompanyCreateOperation(_db).Handle(request, cancellationToken);

        public Task<CompanyDeleteResponse> CompanyDelete(CompanyDeleteCommand request, CancellationToken cancellationToken = default)
            => new CompanyDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingCompanyResponse> FindAllPagingCompany(FindAllPagingCompanyQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingCompanyOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllCompanyResponse> FindAllCompany(FindAllCompanyQuery request, CancellationToken cancellationToken = default)
            => new FindAllCompanyOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdCompanyResponse> FindByIdCompany(FindByIdCompanyQuery request, CancellationToken cancellationToken = default)
            => new FindByIdCompanyOperation(_db).Handle(request, cancellationToken);

        private sealed class CompanyCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public CompanyCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<CompanyCreateResponse> Handle(CompanyCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<CompanyViewModel> resultModel = new Result<CompanyViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var companyModel = await (from i in _db.Companies where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        companyModel.Name = request.Model.Name;
                        companyModel.Type = request.Model.Type;
                        _db.Entry(companyModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new CompanyCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkCompany = (from i in _db.Companies where i.Name == request.Model.Name select i);
                        if (chkCompany.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new CompanyCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var company = request.Model.Adapt<Domain.Company>();
                        _db.Companies.Add(company);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new CompanyCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class CompanyDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public CompanyDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<CompanyDeleteResponse> Handle(CompanyDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<CompanyViewModel> resultModel = new Result<CompanyViewModel>();
                    var chkCompany = await (from i in _db.Companies where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.Companies.Remove(chkCompany);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new CompanyDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingCompanyOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingCompanyOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingCompanyResponse> Handle(FindAllPagingCompanyQuery request, CancellationToken cancellationToken)
                {
                    Result<List<CompanyViewModel>> model = new Result<List<CompanyViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var companies = _db.Companies.Where(x => x.Name.Contains(request.search)).OrderBy(x => x.Name);
                    var companiesList = await companies
                                            .Select(x => new CompanyViewModel
                                            {
                                                Id = x.Id,
                                                Name = x.Name,
                                                Type = x.Type
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = companiesList;

                    return new FindAllPagingCompanyResponse
                    {
                        Company = model,
                        Total = companies.Count()
                    };
                }
            }

        private sealed class FindAllCompanyOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllCompanyOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllCompanyResponse> Handle(FindAllCompanyQuery request, CancellationToken cancellationToken)
                {
                    Result<List<CompanyViewModel>> model = new Result<List<CompanyViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var companies = _db.Companies.WhereAllowed(access).OrderBy(x => x.Name);
                    var companiesList = await companies
                                            .Select(x => new CompanyViewModel
                                            {
                                                Id = x.Id,
                                                Name = x.Name,
                                                Type = x.Type,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = companiesList;

                    return new FindAllCompanyResponse
                    {
                        Company = model
                    };
                }
            }

        private sealed class FindByIdCompanyOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdCompanyOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdCompanyResponse> Handle(FindByIdCompanyQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Companies.FindAsync(request.Id);
                    return new FindByIdCompanyResponse
                    {
                        CompanyResult = model.Adapt<CompanyViewModel>()
                    };
                }
            }

    }
}
