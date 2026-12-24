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
    public interface IUserService
    {
        Task<ChangePassResponse> ChangePass(ChangePassCommand request, CancellationToken cancellationToken = default);
        Task<UserCreateResponse> UserCreate(UserCreateCommand request, CancellationToken cancellationToken = default);
        Task<UserDeleteResponse> UserDelete(UserDeleteCommand request, CancellationToken cancellationToken = default);
        Task<IncreaseUnSuccessfulLoginResponse> IncreaseUnSuccessfulLogin(IncreaseUnSuccessfulLoginCommand request, CancellationToken cancellationToken = default);
        Task<UpdateUserEnableResponse> UpdateUserEnable(UpdateUserEnableCommand request, CancellationToken cancellationToken = default);
        Task<UpdateUserLoginPolicyResponse> UpdateUserLoginPolicy(UpdateUserLoginPolicyCommand request, CancellationToken cancellationToken = default);
        Task<UplaodUserImageResposne> UplaodUserImage(UplaodUserImageCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingUserResponse> FindAllPagingUser(FindAllPagingUserQuery request, CancellationToken cancellationToken = default);
        Task<FindAllUserResponse> FindAllUser(FindAllUserQuery request, CancellationToken cancellationToken = default);
        Task<FindByEmailResponse> FindByEmail(FindByEmailQuery request, CancellationToken cancellationToken = default);
        Task<FindUserByIdEntityResponse> FindUserByIdEntity(FindUserByIdEntityQuery request, CancellationToken cancellationToken = default);
        Task<FindUserByIdResponse> FindUserById(FindUserByIdQuery request, CancellationToken cancellationToken = default);
        Task<FindUserByNationalCodeResponse> FindUserByNationalCode(FindUserByNationalCodeQuery request, CancellationToken cancellationToken = default);
        Task<FindUserByUserNameResponse> FindUserByUserName(FindUserByUserNameQuery request, CancellationToken cancellationToken = default);
        Task<FindUserRoleByUserIdResponse> FindUserRoleByUserId(FindUserRoleByUserIdQuery request, CancellationToken cancellationToken = default);
        Task<FindUserByNameFamilyResponse> FindUserByNameFamily(FindUserByNameFamilyQuery request, CancellationToken cancellationToken = default);
    }
}
