using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.User.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.User
{

public class ChangePassCommand
{
        public string userId { get; set; }
        public string password { get; set; }
    }

public class ChangePassResponse
    {
        public Result<bool> UserResult { get; set; }
    }

public class UserCreateCommand
{
        public UserViewModel Model { get; set; }
        public int MaxUserCreate { get; set; }
        public string ActorUserId { get; set; }
    }

public class UserCreateResponse
    {
        public Result<UserViewModel> Result { get; set; }
    }

public class UserDeleteCommand
{
        public string Id { get; set; }
    }

public class UserDeleteResponse
    {
        public Result<UserViewModel> Result { get; set; }
    }

public class IncreaseUnSuccessfulLoginCommand
{
        public string Id { get; set; }
    }

public class IncreaseUnSuccessfulLoginResponse
    {
        public Result<string> Result { get; set; }
    }

public class UpdateUserEnableCommand
{
        public string Id { get; set; }
    }

public class UpdateUserEnableResponse
    {
        public Result<string> Result { get; set; }
    }

public class UpdateUserLoginPolicyCommand
{
        public string Id { get; set; }
    }

public class UpdateUserLoginPolicyResponse
    {
        public Result<string> Result { get; set; }
    }

public class UplaodUserImageCommand
{
        public IFormFile file { get; set; }
        public string Id { get; set; }
    }

public class UplaodUserImageResposne
    {
        public Result<string> Result { get; set; }
    }

public class FindAllPagingUserQuery
{
        public string search { get; set; }
        public string organizationId { get; set; }
    }

public class FindAllPagingUserResponse
    {
        public Result<List<UserViewModel>> User { get; set; }
        public int Total { get; set; }
    }

public class FindAllUserQuery
{
    }

public class FindAllUserResponse
    {
        public Result<List<UserViewModel>> User { get; set; }
    }

public class FindByEmailQuery
{
        public string Email { get; set; }
    }

public class FindByEmailResponse
    {
        public UserViewModel UserResult { get; set; }
    }

public class FindUserByIdQuery
{
        public string Id { get; set; }
    }

public class FindUserByIdResponse
    {
        public UserViewModel UserResult { get; set; }
    }

public class FindUserByIdEntityQuery
{
        public string Id { get; set; }
    }

public class FindUserByIdEntityResponse
    {
        public Domain.IdentityList.User UserResult { get; set; }
    }

public class FindUserByNationalCodeQuery
{
        public string NationalCode { get; set; }
    }

public class FindUserByNationalCodeResponse
    {
        public UserViewModel UserResult { get; set; }
    }

public class FindUserByUserNameQuery
{
        public string UserName { get; set; }
    }

public class FindUserByUserNameResponse
    {
        public UserViewModel UserResult { get; set; }
    }

public class FindUserRoleByUserIdQuery
{
        public string UserId { get; set; }
    }

public class FindUserRoleByUserIdResponse
    {
        public RoleViewModel RoleResult { get; set; }
    }

public class FindUserByNameFamilyQuery
{
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

public class FindUserByNameFamilyResponse
    {
        public UserViewModel UserResult { get; set; }
    }

    public class UserService : IUserService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;
        private readonly UserManager<Domain.IdentityList.User> _userManager;

        public UserService(AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public Task<ChangePassResponse> ChangePass(ChangePassCommand request, CancellationToken cancellationToken = default)
            => new ChangePassOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<UserCreateResponse> UserCreate(UserCreateCommand request, CancellationToken cancellationToken = default)
            => new UserCreateOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<UserDeleteResponse> UserDelete(UserDeleteCommand request, CancellationToken cancellationToken = default)
            => new UserDeleteOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<IncreaseUnSuccessfulLoginResponse> IncreaseUnSuccessfulLogin(IncreaseUnSuccessfulLoginCommand request, CancellationToken cancellationToken = default)
            => new IncreaseUnSuccessfulLoginOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<UpdateUserEnableResponse> UpdateUserEnable(UpdateUserEnableCommand request, CancellationToken cancellationToken = default)
            => new UpdateUserEnableOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<UpdateUserLoginPolicyResponse> UpdateUserLoginPolicy(UpdateUserLoginPolicyCommand request, CancellationToken cancellationToken = default)
            => new UpdateUserLoginPolicyOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<UplaodUserImageResposne> UplaodUserImage(UplaodUserImageCommand request, CancellationToken cancellationToken = default)
            => new UplaodUserImageOperation(_db, _userManager).Handle(request, cancellationToken);

        public Task<FindAllPagingUserResponse> FindAllPagingUser(FindAllPagingUserQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingUserOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllUserResponse> FindAllUser(FindAllUserQuery request, CancellationToken cancellationToken = default)
            => new FindAllUserOperation(_db).Handle(request, cancellationToken);

        public Task<FindByEmailResponse> FindByEmail(FindByEmailQuery request, CancellationToken cancellationToken = default)
            => new FindByEmailOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserByIdEntityResponse> FindUserByIdEntity(FindUserByIdEntityQuery request, CancellationToken cancellationToken = default)
            => new FindUserByIdEntityOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserByIdResponse> FindUserById(FindUserByIdQuery request, CancellationToken cancellationToken = default)
            => new FindUserByIdOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserByNationalCodeResponse> FindUserByNationalCode(FindUserByNationalCodeQuery request, CancellationToken cancellationToken = default)
            => new FindUserByNationalCodeOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserByUserNameResponse> FindUserByUserName(FindUserByUserNameQuery request, CancellationToken cancellationToken = default)
            => new FindUserByUserNameOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserRoleByUserIdResponse> FindUserRoleByUserId(FindUserRoleByUserIdQuery request, CancellationToken cancellationToken = default)
            => new FindUserRoleByUserIdOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserByNameFamilyResponse> FindUserByNameFamily(FindUserByNameFamilyQuery request, CancellationToken cancellationToken = default)
            => new FindUserByNameFamilyOperation(_db).Handle(request, cancellationToken);

        private sealed class ChangePassOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public ChangePassOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }
                public async Task<ChangePassResponse> Handle(ChangePassCommand request, CancellationToken cancellationToken)
                {
                    Result<bool> resultModel = new Result<bool>();
                    var user = await _userManager.FindByIdAsync(request.userId);
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, request.password);
                    await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Body = true;
                    resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                    return new ChangePassResponse
                    {
                        UserResult = resultModel
                    };
                }
            }

        private sealed class UserCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public UserCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<UserCreateResponse> Handle(UserCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<UserViewModel> resultModel = new Result<UserViewModel>();
                    if (!string.IsNullOrEmpty(request.Model.Id))
                    {
                        var user = await _userManager.FindByIdAsync(request.Model.Id);
                        user.FirstName = request.Model.FirstName;
                        user.LastName = request.Model.LastName;
                        user.FatherName = request.Model.FatherName;
                        user.Gender = request.Model.Gender;
                        user.IsEnable = request.Model.IsEnable;
                        user.PhoneNumber = request.Model.PhoneNumber;
                        user.Mobile = request.Model.Mobile;
                        user.Email = request.Model.Email;
                        user.Address = request.Model.Address;
                        user.UserName = request.Model.UserName;
                        user.NationalCode = request.Model.NationalCode;
                        user.BusinessStructureId = request.Model.BusinessStructureId;
                        user.BirthDate = !string.IsNullOrEmpty(request.Model.PersinBirthDate) ? request.Model.PersinBirthDate.ConvertShamsiToMiladi() : DateTime.Now;
                        if (request.Model.ImageFile != null)
                        {
                            string FileExtension = Path.GetExtension(request.Model.ImageFile.FileName);
                            string NewFileName = string.Concat(user.Id + "_" + DateTime.Now.Minute + DateTime.Now.Second, FileExtension);
                            await request.Model.ImageFile.UploadFileAsync($"wwwroot/upload/userimage/{NewFileName}");
                            user.ImageUrl = NewFileName;
                        }
                        if (string.IsNullOrEmpty(user.SecurityStamp))
                        {
                            user.SecurityStamp = Guid.NewGuid().ToString("N");
                            var stampUpdate = await _userManager.UpdateAsync(user);
                            if (!stampUpdate.Succeeded)
                            {
                                resultModel.Status = "error";
                                resultModel.Code = "error";
                                resultModel.Body = request.Model;
                                resultModel.Message = "خطا ویرایش گردید";
                                return new UserCreateResponse
                                {
                                    Result = resultModel
                                };
                            }
                        }

                        if (!string.IsNullOrEmpty(request.Model.Password))
                        {
                            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                            var resetResult = await _userManager.ResetPasswordAsync(user, token, request.Model.Password);

                            if (!resetResult.Succeeded)
                            {
                                resultModel.Status = "edit";
                                resultModel.Code = "ok";
                                resultModel.Body = request.Model;
                                resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                                return new UserCreateResponse
                                {
                                    Result = resultModel
                                };
                            }

                        }
                        else
                        {
                            var updateResult = await _userManager.UpdateAsync(user);
                            if (!updateResult.Succeeded)
                            {
                                resultModel.Status = "error";
                                resultModel.Code = "error";
                                resultModel.Body = request.Model;
                                resultModel.Message = "خطا ویرایش گردید";
                                return new UserCreateResponse
                                {
                                    Result = resultModel
                                };
                            }
                        }

                        await ReplaceUserCompaniesAsync(user.Id, request.Model.CompanyIds, request.ActorUserId, cancellationToken);
                        await _db.SaveChangesAsync();

                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Body = request.Model;
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new UserCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {

                        //if (request.Model.NationalCode.Length < 10)
                        //{
                        //    resultModel.Status = "error";
                        //    resultModel.Message = "کد ملی را به شکل صحیح وارد نمایید";
                        //    return new UserCreateResponse
                        //    {
                        //        Result = resultModel
                        //    };
                        //}
                        var chkUser = await (from i in _db.Users where i.IsDeleted == false && i.LastName == request.Model.LastName && i.UserName == request.Model.UserName select i).ToListAsync();
                        if (chkUser.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "نام خانوادگی یا نام کاربری تکراری می باشد";
                            return new UserCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        //var chkUserNational = await (from i in _db.Users where i.IsDeleted == false && i.NationalCode == request.Model.NationalCode select i).ToListAsync();
                        //if (chkUserNational.Any())
                        //{
                        //    resultModel.Status = "duplicate";
                        //    resultModel.Message = "کد ملی تکراری می باشد";
                        //    return new UserCreateResponse
                        //    {
                        //        Result = resultModel
                        //    };
                        //}
                        IdentityResult result;

                        var newUser = new Domain.IdentityList.User
                        {
                            FirstName = request.Model.FirstName,
                            LastName = request.Model.LastName,
                            FatherName = request.Model.FatherName,
                            Gender = request.Model.Gender,
                            IsEnable = request.Model.IsEnable,
                            PhoneNumber = request.Model.PhoneNumber,
                            Mobile = request.Model.Mobile,
                            Email = request.Model.Email,
                            Address = request.Model.Address,
                            UserName = request.Model.UserName,
                            NationalCode = request.Model.NationalCode,
                            CreatedDateTime = DateTime.Now,
                            BusinessStructureId = request.Model.BusinessStructureId,
                            BirthDate = request.Model.PersinBirthDate != null ? request.Model.PersinBirthDate.ConvertShamsiToMiladi() : DateTime.Now
                        };
                        if (request.Model.ImageFile != null)
                        {
                            string FileExtension = Path.GetExtension(request.Model.ImageFile.FileName);
                            string NewFileName = string.Concat(newUser.Id + "_" + DateTime.Now.Minute + DateTime.Now.Second, FileExtension);
                            await request.Model.ImageFile.UploadFileAsync($"wwwroot/upload/userimage/{NewFileName}");
                            newUser.ImageUrl = NewFileName;
                        }

                        result = await _userManager.CreateAsync(newUser, request.Model.Password);
                        if (result.Succeeded)
                            await ReplaceUserCompaniesAsync(newUser.Id, request.Model.CompanyIds, request.ActorUserId, cancellationToken);
                        request.Model.Id = newUser.Id;
                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new UserCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

                private async Task ReplaceUserCompaniesAsync(string userId, IEnumerable<long> companyIds, string actorUserId, CancellationToken cancellationToken)
                {
                    var actorAccess = await CompanyAccessResolver.ResolveAsync(_db, actorUserId, cancellationToken);
                    var existing = await _db.UserCompanies.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
                    var postedIds = (companyIds ?? Enumerable.Empty<long>()).Where(x => x > 0 && actorAccess.AllowsCompany(x)).Distinct().ToList();

                    var removable = actorAccess.IsUnrestricted
                        ? existing
                        : existing.Where(x => actorAccess.AllowsCompany(x.CompanyId)).ToList();

                    if (removable.Count > 0)
                        _db.UserCompanies.RemoveRange(removable);

                    var keptIds = existing.Except(removable).Select(x => x.CompanyId).ToHashSet();
                    foreach (var companyId in postedIds.Where(x => !keptIds.Contains(x)))
                    {
                        _db.UserCompanies.Add(new Domain.UserCompany
                        {
                            UserId = userId,
                            CompanyId = companyId
                        });
                    }

                    await _db.SaveChangesAsync(cancellationToken);
                }
            }

        private sealed class UserDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public UserDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<UserDeleteResponse> Handle(UserDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<UserViewModel> resultModel = new Result<UserViewModel>();
                    var user = await _userManager.FindByIdAsync(request.Id);
                    _db.Users.Remove(user);
                    //user.IsDeleted = true;
                    //await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync();
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new UserDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class IncreaseUnSuccessfulLoginOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public IncreaseUnSuccessfulLoginOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<IncreaseUnSuccessfulLoginResponse> Handle(IncreaseUnSuccessfulLoginCommand request, CancellationToken cancellationToken)
                {
                    Result<string> resultModel = new Result<string>();
                    var user = await _userManager.FindByIdAsync(request.Id);
                    user.NumberofUnsuccessfulLogin = user.NumberofUnsuccessfulLogin +1;
                    user.NumberofUnsuccessfulUserCaptcha = user.NumberofUnsuccessfulUserCaptcha + 1;
                    await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Status = "edit";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new IncreaseUnSuccessfulLoginResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class UpdateUserEnableOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public UpdateUserEnableOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<UpdateUserEnableResponse> Handle(UpdateUserEnableCommand request, CancellationToken cancellationToken)
                {
                    Result<string> resultModel = new Result<string>();
                    var user = await _userManager.FindByIdAsync(request.Id);
                    user.IsEnable = false;
                    await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync();

                    resultModel.Status = "edit";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new UpdateUserEnableResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class UpdateUserLoginPolicyOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public UpdateUserLoginPolicyOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<UpdateUserLoginPolicyResponse> Handle(UpdateUserLoginPolicyCommand request, CancellationToken cancellationToken)
                {
                    Result<string> resultModel = new Result<string>();
                    var user = await _userManager.FindByIdAsync(request.Id);
                    user.NumberofUnsuccessfulLogin = 0;
                    user.NumberofUnsuccessfulUserCaptcha = 0;
                    await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync();

                    resultModel.Status = "edit";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new UpdateUserLoginPolicyResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class UplaodUserImageOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                private readonly UserManager<Domain.IdentityList.User> _userManager;
                public UplaodUserImageOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db, UserManager<Domain.IdentityList.User> userManager)
                {
                    _db = db;
                    _userManager = userManager;
                }

                public async Task<UplaodUserImageResposne> Handle(UplaodUserImageCommand request, CancellationToken cancellationToken)
                {
                    Result<string> resultModel = new Result<string>();
                    var user = await _userManager.FindByIdAsync(request.Id);
                    if (request.file != null)
                    {
                        string FileExtension = Path.GetExtension(request.file.FileName);
                        string NewFileName = string.Concat(user.Id + "_" + DateTime.Now.Minute + DateTime.Now.Second, FileExtension);
                        await request.file.UploadFileAsync($"wwwroot/upload/userimage/{NewFileName}");
                        user.ImageUrl = NewFileName;
                    }
                    await _userManager.UpdateAsync(user);
                    await _db.SaveChangesAsync();

                    resultModel.Status = "edit";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new UplaodUserImageResposne
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingUserOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingUserOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingUserResponse> Handle(FindAllPagingUserQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UserViewModel>> model = new Result<List<UserViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var users = _db.Users.Where(x => x.IsDeleted == false).Include(x => x.BusinessStructure).OrderBy(x => x.CreatedDateTime);
                    var userList = await users.Where(x => x.FirstName.Contains(request.search) || x.LastName.Contains(request.search) || x.UserName.Contains(request.search) || x.Mobile.Contains(request.search))
                                            .Select(x => new UserViewModel
                                            {
                                                Id = x.Id,
                                                FirstName = x.FirstName,
                                                LastName = x.LastName,
                                                Mobile = x.Mobile,
                                                Address = x.Address,
                                                IsDeleted = x.IsDeleted,
                                                IsEnable = x.IsEnable,
                                                NationalCode = x.NationalCode,
                                                PostalCode = x.PostalCode,
                                                FatherName = x.FatherName,
                                                BirthDate = x.BirthDate,
                                                RegisterDate = x.RegisterDate,
                                                ImageUrl = x.ImageUrl,
                                                Gender = x.Gender,
                                                UserName = x.UserName,
                                                BusinessStructureId = x.BusinessStructureId,
                                                BusinessStructure = x.BusinessStructureId > 0 ? x.BusinessStructure.Name : "",
                                                NumberofUnsuccessfulUserLogins = x.NumberofUnsuccessfulLogin,
                                                NumberofUnsuccessfulUserCaptcha = x.NumberofUnsuccessfulUserCaptcha,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = userList;

                    return new FindAllPagingUserResponse
                    {
                        User = model,
                        Total = users.Count()
                    };
                }
            }

        private sealed class FindAllUserOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllUserOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllUserResponse> Handle(FindAllUserQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UserViewModel>> model = new Result<List<UserViewModel>>();
                    var userList = await _db.Users.Where(x => x.IsDeleted == false).Select(x => new UserViewModel
                                  {
                                      Id = x.Id.ToString(),
                                      FirstName = x.FirstName,
                                      LastName = x.LastName,
                                      Mobile = x.Mobile,
                                      Address = x.Address,
                                      IsDeleted = x.IsDeleted,
                                      IsEnable = x.IsEnable,
                                      NationalCode = x.NationalCode,
                                      PostalCode = x.PostalCode,
                                      FatherName = x.FatherName,
                                      BirthDate = x.BirthDate,
                                      RegisterDate = x.RegisterDate,
                                      ImageUrl = x.ImageUrl,
                                      Gender = x.Gender,
                                      UserName = x.UserName,
                                      NumberofUnsuccessfulUserLogins = x.NumberofUnsuccessfulLogin,
                                      NumberofUnsuccessfulUserCaptcha = x.NumberofUnsuccessfulUserCaptcha,
                                      PersonalCode = x.UserName
                    }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = userList;

                    return new FindAllUserResponse
                    {
                        User = model
                    };
                }
            }

        private sealed class FindByEmailOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByEmailOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByEmailResponse> Handle(FindByEmailQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.SingleOrDefaultAsync(p => p.Email == request.Email && p.IsDeleted == false);
                    return new FindByEmailResponse
                    {
                        UserResult = new UserViewModel
                        {
                            Id = model.Id,
                            Address = model.Address,
                            Email = model.Email,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            FatherName = model.FatherName,
                            NationalCode = model.NationalCode,
                            ImageUrl = model.ImageUrl,
                            Mobile = model.Mobile,
                            PostalCode = model.PostalCode,
                            UserName = model.UserName,
                            IsDeleted = model.IsDeleted,
                            IsEnable = model.IsEnable,
                            Gender = model.Gender,
                            NumberofUnsuccessfulUserLogins = model.NumberofUnsuccessfulLogin,
                            NumberofUnsuccessfulUserCaptcha = model.NumberofUnsuccessfulUserCaptcha,
                        }
                    };
                }
            }

        private sealed class FindUserByIdEntityOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserByIdEntityOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserByIdEntityResponse> Handle(FindUserByIdEntityQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.FindAsync(request.Id);
                    return new FindUserByIdEntityResponse
                    {
                        UserResult = model
                };
                }
            }

        private sealed class FindUserByIdOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserByIdOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserByIdResponse> Handle(FindUserByIdQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.FindAsync(request.Id);
                    if (model == null)
                    {
                        return new FindUserByIdResponse();
                    }

                    var viewModel = model.Adapt<UserViewModel>();
                    viewModel.CompanyIds = await _db.UserCompanies.AsNoTracking()
                        .Where(x => x.UserId == request.Id)
                        .Select(x => x.CompanyId)
                        .ToListAsync(cancellationToken);

                    return new FindUserByIdResponse
                    {
                        UserResult = viewModel
                    };
                }
            }

        private sealed class FindUserByNationalCodeOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserByNationalCodeOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserByNationalCodeResponse> Handle(FindUserByNationalCodeQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.SingleOrDefaultAsync(p => p.NationalCode == request.NationalCode && p.IsDeleted == false);
                    if(model != null)
                    {
                        return new FindUserByNationalCodeResponse
                        {
                            UserResult = new UserViewModel
                            {
                                Id = model.Id,
                                Address = model.Address,
                                Email = model.Email,
                                FirstName = model.FirstName,
                                LastName = model.LastName,
                                FatherName = model.FatherName,
                                NationalCode = model.NationalCode,
                                ImageUrl = model.ImageUrl,
                                Mobile = model.Mobile,
                                PostalCode = model.PostalCode,
                                UserName = model.UserName,
                                IsDeleted = model.IsDeleted,
                                IsEnable = model.IsEnable,
                                Gender = model.Gender,
                                NumberofUnsuccessfulUserLogins = model.NumberofUnsuccessfulLogin,
                                NumberofUnsuccessfulUserCaptcha = model.NumberofUnsuccessfulUserCaptcha,
                            }
                        };
                    }
                    else
                    {
                        return new FindUserByNationalCodeResponse
                        {
                            UserResult = new UserViewModel { }
                        };
                    }

                }
            }

        private sealed class FindUserByUserNameOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserByUserNameOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserByUserNameResponse> Handle(FindUserByUserNameQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.SingleOrDefaultAsync(p => p.UserName == request.UserName && p.IsDeleted == false);
                    if(model != null)
                    {
                        return new FindUserByUserNameResponse
                        {
                            UserResult = new UserViewModel
                            {
                                Id = model.Id,
                                Address = model.Address,
                                Email = model.Email,
                                FirstName = model.FirstName,
                                LastName = model.LastName,
                                FatherName = model.FatherName,
                                NationalCode = model.NationalCode,
                                ImageUrl = model.ImageUrl,
                                Mobile = model.Mobile,
                                PostalCode = model.PostalCode,
                                UserName = model.UserName,
                                IsDeleted = model.IsDeleted,
                                IsEnable = model.IsEnable,
                                Gender = model.Gender,
                                NumberofUnsuccessfulUserLogins = model.NumberofUnsuccessfulLogin,
                                NumberofUnsuccessfulUserCaptcha = model.NumberofUnsuccessfulUserCaptcha,
                            }
                        };
                    }
                    else
                    {
                        return new FindUserByUserNameResponse
                        {
                            UserResult = new UserViewModel
                            {
                            }
                        };
                    }
                }
            }

        private sealed class FindUserRoleByUserIdOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserRoleByUserIdOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserRoleByUserIdResponse> Handle(FindUserRoleByUserIdQuery request, CancellationToken cancellationToken)
                {
                    RoleViewModel roleModel = new RoleViewModel();
                    var model = await _db.UserRoles.Include(x => x.Role).Include(x => x.User).SingleOrDefaultAsync(p => p.UserId == request.UserId);
                    roleModel.FirstName = model != null ? !string.IsNullOrEmpty(model.UserId) ? model.User.FirstName : "" : "";
                    roleModel.LastName = model != null ? !string.IsNullOrEmpty(model.UserId) ? model.User.LastName : "" : "";
                    roleModel.Mobile = model != null ? !string.IsNullOrEmpty(model.UserId) ? model.User.Mobile : "" : "";
                    roleModel.Role = model != null ? !string.IsNullOrEmpty(model.RoleId) ? model.Role.Name : "" : "";
                    return new FindUserRoleByUserIdResponse
                    {
                        RoleResult = roleModel
                    };
                }
            }

        private sealed class FindUserByNameFamilyOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserByNameFamilyOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserByNameFamilyResponse> Handle(FindUserByNameFamilyQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Users.SingleOrDefaultAsync(p => p.FirstName == request.FirstName && p.LastName == request.LastName && p.IsDeleted == false);
                    if (model != null)
                    {
                        return new FindUserByNameFamilyResponse
                        {
                            UserResult = new UserViewModel
                            {
                                Id = model.Id,
                                Address = model.Address,
                                Email = model.Email,
                                FirstName = model.FirstName,
                                LastName = model.LastName,
                                FatherName = model.FatherName,
                                NationalCode = model.NationalCode,
                                ImageUrl = model.ImageUrl,
                                Mobile = model.Mobile,
                                PostalCode = model.PostalCode,
                                UserName = model.UserName,
                                IsDeleted = model.IsDeleted,
                                IsEnable = model.IsEnable,
                                Gender = model.Gender,
                                NumberofUnsuccessfulUserLogins = model.NumberofUnsuccessfulLogin,
                                NumberofUnsuccessfulUserCaptcha = model.NumberofUnsuccessfulUserCaptcha,
                            }
                        };
                    }
                    else
                    {
                        return new FindUserByNameFamilyResponse
                        {
                            UserResult = new UserViewModel
                            {
                            }
                        };
                    }
                }
            }

    }
}
