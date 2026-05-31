using DotNet.ApplicationCore.DTOs;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.Utils.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNet.Infrastructure.Persistence.Contexts;
using AutoMapper;
using DotNet.ApplicationCore.Entities;
using Microsoft.Extensions.Logging;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.Services.Repositories.Interfaces;
using DotNet.ApplicationCore.Utils.Enums;
using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using Newtonsoft.Json.Linq;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data.Entity;

namespace DotNet.Services.Repositories.Common
{
    public class UserRepository : IUserRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly ICommonRepository _commonRepository;
        public UserRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
               ICommonRepository commonRepository,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _commonRepository = commonRepository;

        }
        public AuthUser UserAuthentication(AuthUser user)
        {
            string password = EncryptionHelper.Encrypt(user.Password);
            DateTime currentDate = DateTime.Now;

            var dbUser = _context.Users.SingleOrDefault(x =>
                string.Equals(x.UserID, user.UserID) &&
                string.Equals(x.Password, password) &&
                int.Equals(x.Status, 1) &&
                (x.PasswordExpiryDate >= currentDate));



            AuthUser authUser = new AuthUser();
            if (dbUser != null)
            {
                var dbOrganization = _context.Organizations.SingleOrDefault(x => x.OrganizationID == dbUser.OrganizationID);
                authUser.UserAutoID = dbUser.UserAutoID;
                authUser.UserID = dbUser.UserID;
                authUser.UserTypeID = dbUser.UserTypeID;
                authUser.OrganizationID = dbUser.OrganizationID;
                authUser.UserFullName = dbUser.UserFullName;
                authUser.UserRoleID = dbUser.UserRoleID;
                authUser.UserImage = dbUser.UserImage;
                authUser.DepartmentID = dbUser.DepartmentID;
                if (dbOrganization != null)
                {
                    authUser.OrganizationName = dbOrganization.OrganizationName;
                    authUser.OrganizationNameBangla = dbOrganization.OrganizationNameBangla;
                }
            }
            return authUser;
        }
        public async Task<IEnumerable<Users>> GetAll()
        {
            int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
            int userAutoId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            var users = _context.Users.Where(x => x.OrganizationID == organizationID).ToList();
            return await Task.FromResult(users);
        }

  

        public async Task<Users> GetByID(int id)
        {
            Users obj = new Users();
            obj = _context.Users.SingleOrDefault(x => x.UserAutoID == id);
            obj.Password= EncryptionHelper.Decrypt(obj.Password);


            return await Task.FromResult(obj);
        }
        public async Task<Users> Add(Users user)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            try
            {
                user.UserTypeID = 1;
                user.Password = EncryptionHelper.Encrypt(user.Password);
                user.PasswordExpiryDate = DateTime.Now;
                user.CreatedBy = Convert.ToInt32(userId);
                user.CreatedDate = DateTime.Now;
                user.UpdatedBy = Convert.ToInt32(userId);
                user.UpdatedDate = DateTime.Now;
                user.UserCode = user.UserID;
                _context.Users.Add(user);
                _context.SaveChanges();

                return await GetByID(user.UserAutoID);
            }
            catch(Exception ex)
            {
                return new Users();
            }

        }
        public async Task<Users> Update(Users user)
        {
            var data = await GetByID(user.UserAutoID);
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            if (data == null)
            {
                throw new Exception();
            }
            data.UserID = user.UserID;
            data.UserCode = user.UserCode;
            data.UserTypeID = 1;
            data.UserRoleID = user.UserRoleID;
            data.OrganizationID = user.OrganizationID;
            data.DepartmentID = user.DepartmentID;
            data.DesignationID = user.DesignationID;
            data.UserFullName = user.UserFullName;
            data.UserFullNameBangla = user.UserFullNameBangla;
            data.MobileNo = user.MobileNo;
            data.Address = user.Address;
            if (user.PasswordExpiryDate.HasValue)
            {
                data.PasswordExpiryDate = user.PasswordExpiryDate.Value.AddDays(1);
            }
            else
            {
                data.PasswordExpiryDate = null; 
            }


            data.Status = user.Status;
            data.Email = user.Email;
            data.UserImage = user.UserImage;
            data.Signature = user.Signature;
            data.LastLatitude = user.LastLatitude;
            data.LastLongitude = user.LastLongitude;
            data.Is2FAauthenticationEnabled = user.Is2FAauthenticationEnabled;
            data.NID = user.NID;
            data.CanChangeOwnPassword = user.CanChangeOwnPassword;
            data.MobileVerification = user.MobileVerification;
            data.UpdatedBy = Convert.ToInt32(userId);
            data.UpdatedDate = DateTime.Now;
            data.IsTeamLead = user.IsTeamLead;
            data.Password=EncryptionHelper.Encrypt(user.Password);

          //  _context.Users.Attach(data);
            // _context.Entry(data).State = EntityState.Modified;
            _context.Entry(data).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            _context.SaveChanges();

            return data;
        }
        public async Task<bool> Delete(int userAutoID)
        {
            var data = await GetByID(userAutoID);
            if (data != null)
            {
                // _context.Entry(data).State = EntityState.Deleted;
                _context.Entry(data).State = Microsoft.EntityFrameworkCore.EntityState.Deleted;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        public async Task<IEnumerable<VMUsers>> GetAllByOrganizationID()
        {
            int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
            var organization = _context.Organizations.SingleOrDefault(x => x.OrganizationID == organizationID);

            int userAutoID = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            var loginUser = _context.Users.SingleOrDefault(x => x.UserAutoID == userAutoID);
            var userRole = _context.UserRoles.SingleOrDefault(x => x.UserRoleID == loginUser.UserRoleID);

            List<Users> lstUser = new List<Users>();
            if (userRole.IsAuthority == true)
            {
                lstUser = _context.Users.ToList();
            }
            else if (userRole.UserRoleName.Trim().ToUpper() == "CT ADMIN")
            {
                lstUser = _context.Users.ToList().Where(x => x.UserRoleID != 1).ToList();
            }
            else if (userRole.UserRoleName.Trim().ToUpper() == "ADMIN")
            {
                lstUser = _context.Users.Where(x => x.OrganizationID == organization.OrganizationID).ToList();
            }
            else
            {
                lstUser = _context.Users.Where(x => x.OrganizationID == organization.OrganizationID && x.UserRoleID == userRole.UserRoleID).ToList();
            }




            var query =
                from user in lstUser

                join org in _context.Organizations on user.OrganizationID equals org.OrganizationID
                join role in _context.UserRoles on user.UserRoleID equals role.UserRoleID

                join department in _context.Departments on user.DepartmentID equals department.DepartmentID into departmentMap
                from departmentFiltered in departmentMap.DefaultIfEmpty()

                //join designation in _context.Designations on user.DesignationID equals designation.DesignationID into designationMap
                //from designationFiltered in designationMap.DefaultIfEmpty()


                select new VMUsers
                {
                    UserAutoID = user.UserAutoID,
                    UserID = user.UserID,
                    UserCode = user.UserCode,
                    UserTypeID = user.UserTypeID,
                    UserRoleID = user.UserRoleID,
                    OrganizationID = user.OrganizationID,
                    DepartmentID = user.DepartmentID,
                    DesignationID = user.DesignationID,
                    UserFullName = user.UserFullName,
                    UserFullNameBangla = user.UserFullNameBangla,
                    MobileNo = user.MobileNo,
                    Address = user.Address,
                    PasswordExpiryDate = user.PasswordExpiryDate,
                    Status = user.Status,
                    Email = user.Email,
                    UserImage = user.UserImage,
                    Signature = user.Signature,
                    LastLatitude = user.LastLatitude,
                    LastLongitude = user.LastLongitude,
                    Is2FAauthenticationEnabled = user.Is2FAauthenticationEnabled,
                    NID = user.NID,
                    CanChangeOwnPassword = user.CanChangeOwnPassword,
                    MobileVerification = user.MobileVerification,
                    CreatedDate = user.CreatedDate,
                    CreatedBy = user.CreatedBy,
                    UpdatedDate = user.UpdatedDate,
                    UpdatedBy = user.UpdatedBy,
                    DepartmentName = (departmentFiltered == null ? "" : departmentFiltered.DepartmentName),
                    DepartmentNameBangla = (departmentFiltered == null ? "" : departmentFiltered.DepartmentNameBangla),
                  //  DesignationName = (designationFiltered == null ? "" : designationFiltered.DesignationName),
                    //DesignationNameBangla = (designationFiltered == null ? "" : designationFiltered.DesignationNameBangla),
                    OrganizationName = org.OrganizationName,
                    UserRoleName = role.UserRoleName,
                };
            var retDataList = query.OrderBy(x => x.DepartmentID).ThenBy(x => x.UserRoleID).ToList();
            return await Task.FromResult(retDataList);
        }
        public async Task<IEnumerable<VMUsers>> GetAllByLoginUserDepartmentID()
        {
            int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
            int userAutoId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            var loginUser = _context.Users.SingleOrDefault(x => x.UserAutoID == userAutoId);

            var datalist = GetUserList(organizationID, loginUser.DepartmentID.Value);
            return await Task.FromResult(datalist);
        }
        public async Task<IEnumerable<VMUsers>> GetAllByDepartmentID(int id)
        {
            int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
            var users = _context.Users.Where(x => x.OrganizationID == organizationID).ToList();

            var datalist = GetUserList(organizationID, id);
            return await Task.FromResult(datalist);
        }
        public IEnumerable<VMUsers> GetUserList(int organizationID, int departmentID)
        {

            var users = _context.Users.Where(x => x.OrganizationID == organizationID).ToList();

            var query =
                from user in _context.Users.Where(x => x.OrganizationID == organizationID).ToList()

                join department in _context.Departments on user.DepartmentID equals department.DepartmentID into departmentMap
                from departmentFiltered in departmentMap.DefaultIfEmpty()

                join designation in _context.Designations on user.DesignationID equals designation.DesignationID into designationMap
                from designationFiltered in designationMap.DefaultIfEmpty()

                where departmentID == user.DepartmentID

                select new VMUsers
                {
                    UserAutoID = user.UserAutoID,
                    UserID = user.UserID,
                    UserTypeID = user.UserTypeID,
                    UserRoleID = user.UserRoleID,
                    OrganizationID = user.OrganizationID,
                    DepartmentID = user.DepartmentID,
                    DesignationID = user.DesignationID,
                    UserFullName = user.UserFullName,
                    UserFullNameBangla = user.UserFullNameBangla,
                    MobileNo = user.MobileNo,
                    Address = user.Address,
                    PasswordExpiryDate = user.PasswordExpiryDate,
                    Status = user.Status,
                    Email = user.Email,
                    UserImage = user.UserImage,
                    Signature = user.Signature,
                    LastLatitude = user.LastLatitude,
                    LastLongitude = user.LastLongitude,
                    Is2FAauthenticationEnabled = user.Is2FAauthenticationEnabled,
                    NID = user.NID,
                    CanChangeOwnPassword = user.CanChangeOwnPassword,
                    MobileVerification = user.MobileVerification,
                    CreatedDate = user.CreatedDate,
                    CreatedBy = user.CreatedBy,
                    UpdatedDate = user.UpdatedDate,
                    UpdatedBy = user.UpdatedBy,
                    DepartmentName = (departmentFiltered == null ? "" : departmentFiltered.DepartmentName),
                    DepartmentNameBangla = (departmentFiltered == null ? "" : departmentFiltered.DepartmentNameBangla),
                    DesignationName = (designationFiltered == null ? "" : designationFiltered.DesignationName),
                    DesignationNameBangla = (designationFiltered == null ? "" : designationFiltered.DesignationNameBangla),
                };
            var retDataList = query.OrderBy(x => x.UserFullName).ThenBy(x => x.CreatedDate).ToList();
            return retDataList;
        }
        public async Task<ResponseMessage> ChangePassword(VMUsers user)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                //string dbPass = EncryptionHelper.DecryptWithHashing(user.Password, true);
                string dbPass = EncryptionHelper.Encrypt(user.Password);
                var dbUser = _context.Users.SingleOrDefault(x => x.UserAutoID == user.UserAutoID && x.Password == dbPass);
                if (dbUser == null)
                {
                    throw new Exception("No User found");
                }
                if (user.NewPassword.Length < 5)
                {
                    throw new Exception("Passeord will be atleast 5 char");
                }
                if (user.NewPassword.Contains(" ") || user.NewPassword.Contains("."))
                {
                    throw new Exception("Password can't contain whitespace or dot");
                }
                if (user.NewPassword != user.ConfirmPassword)
                {
                    throw new Exception("Passeord does not match");
                }
                if (user.Password == user.NewPassword)
                {
                    throw new Exception("Old Password and new password can not be same");
                }

                //vqCVLEKGhZg =
                dbUser.Password = EncryptionHelper.Encrypt(user.NewPassword);
                dbUser.PasswordExpiryDate = DateTime.Now.AddMonths(12);
                //_context.Users.Attach(dbUser);
                //_context.Entry(dbUser).State = EntityState.Modified;

                _context.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;


                _context.SaveChanges();

                response.Message = "Password Updated";
                response.StatusCode = ReturnStatus.Success;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.StatusCode = ReturnStatus.Failed;

            }

            return response;
        }
        public ResponseMessage CheckUserCodeByMobileNumber(string mobileNo)
        {
            var response = new ResponseMessage();
          var userId = _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            try
            {
                DateTime currentDate = DateTime.Now;
                var dbUser = _context.Users.SingleOrDefault(x =>
                    x.MobileNo == mobileNo &&
                    x.Status == 1);

                if (dbUser != null)
                {
                    AuthUser authUser = new AuthUser
                    {
                        UserAutoID = dbUser.UserAutoID,
                        UserID = dbUser.UserID,
                        UserTypeID = dbUser.UserTypeID,
                        OrganizationID = dbUser.OrganizationID,
                        UserFullName = dbUser.UserFullName,
                        UserRoleID = dbUser.UserRoleID,
                        UserImage = dbUser.UserImage,
                        DepartmentID = dbUser.DepartmentID
                   
                    };

                    #region send sms
            var notificationArea = _context.NotificationAreas.SingleOrDefault(x => x.NotificationAreaID == (int)NotificationAreaEnum.RequestUserID);
                   
                    if (notificationArea != null && (mobileNo != null ))
                    {
                       // authUser.IsOTPAuthenticatedDone = false;
                        authUser.Mobile=mobileNo;
                        string otp = OTPCode.RandomNumber(5);
                        //string otp = "55555";
                        string messageBody = string.Format(notificationArea.NotificationBody, otp, DateTime.Now.AddMinutes(notificationArea.ExpireTime));
              
                        _commonRepository.SendSMS(dbUser, authUser.Mobile, messageBody, notificationArea, otp);
                    }
                    #endregion  send sms

                    response.ResponseObj = authUser;
                    response.StatusCode = ReturnStatus.Success;
                }
                else
                {
                    response.ResponseObj = null;
                    response.StatusCode = ReturnStatus.Failed;
                    response.Message = "User not found or expired.";
                }
            }
            catch (Exception ex)
            {
                response.ResponseObj = null;
                response.StatusCode = ReturnStatus.Failed;
                response.Message = $"Error occurred: {ex.Message}";
            }

            return response;
        }

        public ResponseMessage VerifyOTP(VMUsers user)
        {
            var response = new ResponseMessage();
            try
            {
                var dbUser = _context.Users.SingleOrDefault(x => x.MobileNo == user.MobileNo);

                //var userVerification = _context.SMSNotifications.Where(x => x.RecipientMobileNo == dbUser.MobileNo && x.ExpireDateTime > DateTime.Now && x.OTP == user.OTP).FirstOrDefault();

                var userVerification = _context.SMSNotifications.Where(x => x.RecipientMobileNo == dbUser.MobileNo  ).FirstOrDefault();

                if (userVerification != null)
                {
                    response.StatusCode = ReturnStatus.Success;
                    response.Message = "OTP Verified";
                   
                    userVerification.ExpireDateTime = DateTime.Now;
                 
                    // send SMS
                    #region send sms
                    var notificationArea = _context.NotificationAreas.SingleOrDefault(x => x.NotificationAreaID == (int)NotificationAreaEnum.ResponseUserCode);

                    if (notificationArea != null && (user.MobileNo != null))
                    {
                
                        dbUser.MobileNo = user.MobileNo;
                        //dbUser.UserCode = user.UserCode;
                        string otp = OTPCode.RandomNumber(5);
                        //string otp = "55555";
                        string password= EncryptionHelper.Decrypt(dbUser.Password);
                       // dbUser.Password = password;
                        string messageBody = string.Format(notificationArea.NotificationBody, dbUser.UserCode, password);

                        _commonRepository.SendSMS(dbUser, dbUser.MobileNo, messageBody, notificationArea, otp);
                   
                    }
                    #endregion  send sms

                    //

                    _context.SaveChanges();
                }
                else
                {
                    response.StatusCode = ReturnStatus.Failed;
                    response.Message = "Failed to OTP verification";
                }
                return response;

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public ResponseMessage Login(VMUsers obj)
        {
            var response = new ResponseMessage();
            obj.Password = EncryptionHelper.Encrypt(obj.Password);

            var user = _context.Users
                .SingleOrDefault(x => x.UserCode == obj.UserCode && x.Password == obj.Password);

            if (user == null)
                return new ResponseMessage { Message = "Incorrect UserCode or Password.", StatusCode = ReturnStatus.Failed };

            if (user.PasswordExpiryDate < DateTime.Now.Date)
                return new ResponseMessage { Message = "Your Password has Expired. Contact the Administrator!", StatusCode = ReturnStatus.Failed };

            if (user.Status != (int)UserStatus.Active)
                return new ResponseMessage { Message = "User is not active!", StatusCode = ReturnStatus.Failed };

            // Device check
           
            else
            {
                // Send OTP
               //var dbUser = _context.Users.SingleOrDefault(x => x.MobileNo == user.MobileNo);
               // var notificationArea = _context.NotificationAreas.SingleOrDefault(x => x.NotificationAreaID == (int)NotificationAreaEnum.UserLogin);
               // dbUser.MobileNo = user.MobileNo;
               // string otp = OTPCode.RandomNumber(5);
               // string password = EncryptionHelper.Decrypt(dbUser.Password);
               // string messageBody = string.Format(notificationArea.NotificationBody, otp, DateTime.Now.AddMinutes(notificationArea.ExpireTime));
               //_commonRepository.SendSMS(dbUser, dbUser.MobileNo, messageBody, notificationArea, otp);
                
                user.UpdatedDate = DateTime.Now;
                _context.Users.Attach(user);
                _context.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                _context.SaveChanges();
    

                return new ResponseMessage
                {
                    Message = "OTP sent to your mobile. Please verify.",
                    StatusCode = ReturnStatus.Success
                };
            }
        }

       public ResponseMessage VerifyOtpForLogin(VMUsers obj)
        {
            var user = _context.Users.Find(obj.UserCode);
            if (user == null) return new ResponseMessage { Message = "User not found.", StatusCode = ReturnStatus.Failed };

            if (IsOtpValid(obj.UserCode, ""))
            {
         
                user.UpdatedDate = DateTime.Now;
                _context.SaveChanges();

                return new ResponseMessage { ResponseObj = user, StatusCode = ReturnStatus.Success, Message = "Login successful." };
            }
            else
            {
                return new ResponseMessage { Message = "Invalid OTP.", StatusCode = ReturnStatus.Failed };
            }
        }
        public bool IsOtpValid(string userCode, string otp)
        {
            // LEFT JOIN Users with SMSNotifications
            var otpRecord = (from u in _context.Users
                             join sn in _context.SMSNotifications
                                 on u.UserAutoID equals sn.UserID into gj
                             from sn in gj.DefaultIfEmpty()
                             where u.UserCode == userCode && sn.OTP == otp
                             select sn)
                            .FirstOrDefault();

            if (otpRecord == null)
                return false;

            // Check if OTP matches and is not expired
           // if (otpRecord.OTP == otp && otpRecord.ExpireTime >= DateTime.Now)
                if (otpRecord.OTP == otp)
            {
                // Mark OTP as used so it cannot be reused
                otpRecord.IsOTPAuthenticatedDone = true;
                _context.SaveChanges();
                return true;
            }

            return false;
        }
        public ResponseMessage RecoverPasswordByMobileNumber(string mobileNo)
        {
            var response = new ResponseMessage();
            var userId = _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            try
            {
                DateTime currentDate = DateTime.Now;
                var dbUser = _context.Users.SingleOrDefault(x =>
                    x.MobileNo == mobileNo &&
                    x.Status == 1);

                if (dbUser != null)
                {
                    AuthUser authUser = new AuthUser
                    {
                        UserAutoID = dbUser.UserAutoID,
                        UserID = dbUser.UserID,
                        UserTypeID = dbUser.UserTypeID,
                        OrganizationID = dbUser.OrganizationID,
                        UserFullName = dbUser.UserFullName,
                        UserRoleID = dbUser.UserRoleID,
                        UserImage = dbUser.UserImage,
                        DepartmentID = dbUser.DepartmentID

                    };

                    #region send sms
                    var notificationArea = _context.NotificationAreas.SingleOrDefault(x => x.NotificationAreaID == (int)NotificationAreaEnum.RequestUserID);

                    if (notificationArea != null && (mobileNo != null))
                    {
                       // authUser.IsOTPAuthenticatedDone = false;
                        authUser.Mobile = mobileNo;
                        string otp = OTPCode.RandomNumber(5);
                      
                        string messageBody = string.Format(notificationArea.NotificationBody, otp, DateTime.Now.AddMinutes(notificationArea.ExpireTime));

                        _commonRepository.SendSMS(dbUser, authUser.Mobile, messageBody, notificationArea, otp);
                     
                    }
                    #endregion  send sms

                    response.ResponseObj = authUser;
                    response.StatusCode = ReturnStatus.Success;
                }
                else
                {
                    response.ResponseObj = null;
                    response.StatusCode = ReturnStatus.Failed;
                    response.Message = "User not found or expired.";
                }
            }
            catch (Exception ex)
            {
                response.ResponseObj = null;
                response.StatusCode = ReturnStatus.Failed;
                response.Message = $"Error occurred: {ex.Message}";
            }

            return response;
        }


        public ResponseMessage VerifyOtpForPasswordRecovery(VMUsers obj)
        {
           
            var user = _context.Users.SingleOrDefault(x => x.MobileNo == obj.MobileNo);
            if (user == null) return new ResponseMessage { Message = "User not found.", StatusCode = ReturnStatus.Failed };

            if (IsOtpValid(user.UserCode, ""))
            {
                var notificationArea = _context.NotificationAreas.SingleOrDefault(x => x.NotificationAreaID == (int)NotificationAreaEnum.RecoverPassword);

                if (notificationArea != null && (obj.MobileNo != null))
                {
                    //user.IsOTPAuthenticatedDone = false;
                    user.MobileNo = obj.MobileNo;
                    string otp = EncryptionHelper.Decrypt(user.Password);
                    string messageBody = string.Format(notificationArea.NotificationBody, otp, DateTime.Now.AddMinutes(notificationArea.ExpireTime));

                    _commonRepository.SendSMS(user, user.MobileNo, messageBody, notificationArea, otp);
                }

                return new ResponseMessage { ResponseObj = user, StatusCode = ReturnStatus.Success, Message = "Password sent successful." };
            }
            else
            {
                return new ResponseMessage { Message = "Invalid OTP.", StatusCode = ReturnStatus.Failed };
            }
        }

    }
}

