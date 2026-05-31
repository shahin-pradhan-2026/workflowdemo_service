using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Repositories.Interfaces.Common
{

    public interface IUserRepository 
    {
        AuthUser UserAuthentication(AuthUser userResponse);
        Task<IEnumerable<Users>> GetAll();
        Task<Users> GetByID(int id);
        Task<Users> Add(Users entity);
        Task<Users> Update(Users entity);
        Task<bool> Delete(int id);
        Task<IEnumerable<VMUsers>> GetAllByOrganizationID();
        Task<IEnumerable<VMUsers>> GetAllByDepartmentID(int id);
        Task<IEnumerable<VMUsers>> GetAllByLoginUserDepartmentID();
        Task<ResponseMessage> ChangePassword(VMUsers user);
        ResponseMessage CheckUserCodeByMobileNumber(string mobileNo);
        ResponseMessage VerifyOTP(VMUsers user);
        ResponseMessage Login(VMUsers obj);
        ResponseMessage VerifyOtpForLogin(VMUsers user);
        ResponseMessage RecoverPasswordByMobileNumber(string mobileNo);
        ResponseMessage VerifyOtpForPasswordRecovery(VMUsers obj);

    }
}
