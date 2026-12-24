using AfaEnergyDashboard.Application.BusinessStructure;

using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;

using AfaEnergyDashboard.Application.Utilities;

using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;

using Mapster;

using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.BusinessStructure

{

public class BusinessStructureCreateCommand

{

        public BusinessStructureViewModel Model { get; set; }

    }

public class BusinessStructureCreateResponse

    {

        public Result<ViewModels.BusinessStructureViewModel> Result { get; set; }

    }

public class BusinessStructureDeleteCommand

{

        public long Id { get; set; }

    }

public class BusinessStructureDeleteResponse

    {

        public Result<BusinessStructureViewModel> Result { get; set; }

    }

public class FindAllBusinessStructureQuery

{

    }

public class FindAllBusinessStructureResponse

    {

        public Result<List<BusinessStructureViewModel>> BusinessStructure { get; set; }

    }

public class FindAllPagingBusinessStructureQuery

{

        public string search { get; set; }

    }

public class FindAllPagingBusinessStructureResponse

    {

        public Result<List<BusinessStructureViewModel>> BusinessStructure { get; set; }

        public int Total { get; set; }

    }

public class FindByIdBusinessStructureQuery

{

        public long Id { get; set; }

    }

public class FindByIdBusinessStructureResponse

    {

        public BusinessStructureViewModel BusinessStructureResult { get; set; }

    }

public class FindByNameBusinessStructureQuery

{

        public string Name { get; set; }

    }

public class FindByNameBusinessStructureResponse

    {

        public BusinessStructureViewModel BusinessStructureResult { get; set; }

    }

    public class BusinessStructureService : IBusinessStructureService

    {

        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public BusinessStructureService(AfaEnergyDashboardPostgreDbContext db)

        {

            _db = db;

        }

        public Task<BusinessStructureCreateResponse> BusinessStructureCreate(BusinessStructureCreateCommand request, CancellationToken cancellationToken = default)

            => new BusinessStructureCreateOperation(_db).Handle(request, cancellationToken);

        public Task<BusinessStructureDeleteResponse> BusinessStructureDelete(BusinessStructureDeleteCommand request, CancellationToken cancellationToken = default)

            => new BusinessStructureDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingBusinessStructureResponse> FindAllPagingBusinessStructure(FindAllPagingBusinessStructureQuery request, CancellationToken cancellationToken = default)

            => new FindAllPagingBusinessStructureOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllBusinessStructureResponse> FindAllBusinessStructure(FindAllBusinessStructureQuery request, CancellationToken cancellationToken = default)

            => new FindAllBusinessStructureOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdBusinessStructureResponse> FindByIdBusinessStructure(FindByIdBusinessStructureQuery request, CancellationToken cancellationToken = default)

            => new FindByIdBusinessStructureOperation(_db).Handle(request, cancellationToken);

        public Task<FindByNameBusinessStructureResponse> FindByNameBusinessStructure(FindByNameBusinessStructureQuery request, CancellationToken cancellationToken = default)

            => new FindByNameBusinessStructureOperation(_db).Handle(request, cancellationToken);

        private sealed class BusinessStructureCreateOperation{

                private readonly AfaEnergyDashboardPostgreDbContext _db;

                public BusinessStructureCreateOperation(AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<BusinessStructureCreateResponse> Handle(BusinessStructureCreateCommand request, CancellationToken cancellationToken)

                {

                    Result<BusinessStructureViewModel> resultModel = new Result<BusinessStructureViewModel>();

                    if (request.Model.Id > 0)

                    {

                        var departmentModel = await (from i in _db.BusinessStructures where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);

                        departmentModel.Name = request.Model.Name;

                        departmentModel.IsEnable = request.Model.IsEnable;

                        _db.Entry(departmentModel).State = EntityState.Modified;

                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Status = "edit";

                        resultModel.Code = "ok";

                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";

                        return new BusinessStructureCreateResponse

                        {

                            Result = resultModel

                        };

                    }

                    else

                    {

                        var chkDepartment = (from i in _db.BusinessStructures where i.IsDeleted == false && i.Name == request.Model.Name select i);

                        if (chkDepartment.Any())

                        {

                            resultModel.Status = "duplicate";

                            resultModel.Message = "اطلاعات تکراری می باشد";

                            return new BusinessStructureCreateResponse

                            {

                                Result = resultModel

                            };

                        }

                        var businessStructure = request.Model.Adapt<AfaEnergyDashboard.Domain.BusinessStructure>();

                        _db.BusinessStructures.Add(businessStructure);

                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;

                        resultModel.Status = "insert";

                        resultModel.Code = "ok";

                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";

                        return new BusinessStructureCreateResponse

                        {

                            Result = resultModel

                        };

                    }

                }

            }

        private sealed class BusinessStructureDeleteOperation{

                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public BusinessStructureDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<BusinessStructureDeleteResponse> Handle(BusinessStructureDeleteCommand request, CancellationToken cancellationToken)

                {

                    Result<BusinessStructureViewModel> resultModel = new Result<BusinessStructureViewModel>();

                    var chkBusinessStructure = await (from i in _db.BusinessStructures where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);

                    _db.BusinessStructures.Remove(chkBusinessStructure);

                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Status = "ok";

                    resultModel.Code = "ok";

                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";

                    return new BusinessStructureDeleteResponse

                    {

                        Result = resultModel

                    };

                }

            }

        private sealed class FindAllPagingBusinessStructureOperation{

                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public FindAllPagingBusinessStructureOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<FindAllPagingBusinessStructureResponse> Handle(FindAllPagingBusinessStructureQuery request, CancellationToken cancellationToken)

                {

                    Result<List<BusinessStructureViewModel>> model = new Result<List<BusinessStructureViewModel>>();

                    if (string.IsNullOrEmpty(request.search))

                        request.search = "";

                    var businessStructure = _db.BusinessStructures.Where(x => x.Name.Contains(request.search)).OrderBy(x => x.Name);

                    var businessStructureList = await businessStructure

                                            .Select(x => new BusinessStructureViewModel

                                            {

                                                Id = x.Id,

                                                Name = x.Name,

                                                IsDeleted = x.IsDeleted,

                                                IsEnable = x.IsEnable,

                                                ParentId = x.ParentId,

                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = businessStructureList;

        ;

                    return new FindAllPagingBusinessStructureResponse

                    {

                        BusinessStructure = model,

                        Total = businessStructure.Count()

                    };

                }

            }

        private sealed class FindAllBusinessStructureOperation{

                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public FindAllBusinessStructureOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<FindAllBusinessStructureResponse> Handle(FindAllBusinessStructureQuery request, CancellationToken cancellationToken)

                {

                    Result<List<BusinessStructureViewModel>> model = new Result<List<BusinessStructureViewModel>>();

                    var businessStructure = _db.BusinessStructures.OrderBy(x => x.Name);

                    var businessStructureList = await businessStructure

                                            .Select(x => new BusinessStructureViewModel

                                            {

                                                Id = x.Id,

                                                Name = x.Name,

                                                IsDeleted = x.IsDeleted,

                                                IsEnable = x.IsEnable,

                                                ParentId = x.ParentId,

                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = businessStructureList;

                    return new FindAllBusinessStructureResponse

                    {

                        BusinessStructure = model

                    };

                }

            }

        private sealed class FindByIdBusinessStructureOperation{

                private readonly AfaEnergyDashboardPostgreDbContext _db;

                public FindByIdBusinessStructureOperation(AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<FindByIdBusinessStructureResponse> Handle(FindByIdBusinessStructureQuery request, CancellationToken cancellationToken)

                {

                    var model = await _db.BusinessStructures.SingleOrDefaultAsync(x => x.Id == request.Id);

                    BusinessStructureViewModel businessStructureViewModel = new BusinessStructureViewModel();

                    businessStructureViewModel.Id = model.Id;

                    businessStructureViewModel.ParentId = model.ParentId;

                    businessStructureViewModel.Name = model.Name;

                    businessStructureViewModel.IsDeleted = model.IsDeleted;

                    businessStructureViewModel.IsEnable = model.IsEnable;

                    return new FindByIdBusinessStructureResponse

                    {

                        BusinessStructureResult = businessStructureViewModel

                    };

                }

            }

        private sealed class FindByNameBusinessStructureOperation{

                private readonly AfaEnergyDashboardPostgreDbContext _db;

                public FindByNameBusinessStructureOperation(AfaEnergyDashboardPostgreDbContext db)

                {

                    _db = db;

                }

                public async Task<FindByNameBusinessStructureResponse> Handle(FindByNameBusinessStructureQuery request, CancellationToken cancellationToken)

                {

                    var model = await _db.BusinessStructures.Where(x => x.Name == request.Name).SingleOrDefaultAsync(cancellationToken);

                    return new FindByNameBusinessStructureResponse

                    {

                        BusinessStructureResult = model.Adapt<BusinessStructureViewModel>()

                    };

                }

            }

    }

}
