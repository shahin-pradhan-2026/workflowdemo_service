using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Utils;
using DotNet.Services.Services.Common;
using DotNet.Services.Services.Infrastructure;
using DotNet.Services.Services.Interfaces.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Threading.Tasks;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.WebApi.Controllers.Common
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IPermissionService _permissionService;
        private readonly IGlobalSettingService _globalSettingService;
        private readonly ITokenService tokenService;
        private readonly AppSettingsJson appSettingsJson;
        public AuthenticateController(
            ITokenService tokenService, 
            IUserService userService,
            IPermissionService permissionService,
            IGlobalSettingService globalSettingService,
            IOptionsSnapshot<AppSettingsJson> optionsSnapshot
            )
        {
            this.tokenService = tokenService;
            _userService = userService;
            _permissionService = permissionService;
            _globalSettingService = globalSettingService;
            appSettingsJson = optionsSnapshot.Value;
        }
        [HttpPost("authenticate"), AllowAnonymous]
        public async Task<IActionResult> Authenticate(AuthUser user)
        {
            ResponseMessage resMes = _userService.UserAuthentication(user);
            
            AuthUser authUser = (AuthUser)resMes.ResponseObj;
            if (authUser== null || authUser.UserAutoID == 0)
            {
                resMes.StatusCode = ReturnStatus.Failed;
                return await Task.FromResult(Ok(resMes));
            }

            authUser.TokenResult = tokenService.BuildToken(authUser);
            var lstPermission = await _permissionService.GetListByUserRoleID(authUser.UserRoleID);
            lstPermission = _permissionService.MakeListWithChild((List<Permission>)lstPermission);
            authUser.Permissions = (List<PermissionDTO>)lstPermission;
            authUser.GlobalSettings = await _globalSettingService.GetAllWithUserOrganization();
            resMes.ResponseObj = authUser;

            resMes.StatusCode = ReturnStatus.Success;
            return await Task.FromResult(Ok(resMes));
        }

        [HttpPost("checkUserCodeByMobileNumber"), AllowAnonymous]
        public async Task<IActionResult> CheckUserCodeByMobileNumber(string mobileNo)
        {
            ResponseMessage resMes = _userService.CheckUserCodeByMobileNumber(mobileNo);
            AuthUser? authUser = resMes.ResponseObj as AuthUser;

            if (authUser == null || authUser.UserAutoID == 0)
            {
                resMes.StatusCode = ReturnStatus.Failed;
                return Ok(resMes);
            }

            resMes.ResponseObj = authUser;
            resMes.StatusCode = ReturnStatus.Success;

            return Ok(resMes);
        }

        [HttpPost]
        [Route("verifyOTP")]
        public IActionResult VerifyOTP(VMUsers user)
        {
            try
            {
                ResponseMessage resMes = _userService.VerifyOTP(user);
                if (resMes.StatusCode == ReturnStatus.Success)
                    return Ok(resMes);
                return BadRequest(resMes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseMessage
                {
                    StatusCode = ReturnStatus.Failed,
                    Message = ex.Message
                });
            }
        }
        [HttpPost]
        [Route("login")]
        public IActionResult Login(VMUsers user)
        {
            try
            {
                ResponseMessage response = _userService.Login(user);

                if (response.StatusCode == ReturnStatus.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
            }
            catch (Exception ex)
            {
                var response = new ResponseMessage
                {
                    Message = ex.Message,
                    StatusCode = ReturnStatus.Failed
                };

                // logManager.SaveExceptionLog(ex, ex.Message, this.GetType().Name, "Login");

                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        [Route("verifyOTPForLogin")]
        public IActionResult VerifyOTPForLogin(VMUsers user)
        {
            try
            {
                ResponseMessage resMes = _userService.VerifyOtpForLogin(user);
                if (resMes.StatusCode == ReturnStatus.Success)
                    return Ok(resMes);
                return BadRequest(resMes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseMessage
                {
                    StatusCode = ReturnStatus.Failed,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("recoverPasswordByMobileNumber"), AllowAnonymous]
        public async Task<IActionResult> RecoverPasswordByMobileNumber(string mobileNo)
        {
           ResponseMessage resMes = _userService.RecoverPasswordByMobileNumber(mobileNo);
            AuthUser? authUser = resMes.ResponseObj as AuthUser;
            if (authUser == null || authUser.UserAutoID == 0)
            {
                resMes.StatusCode = ReturnStatus.Failed;
                return Ok(resMes);
            }
            resMes.ResponseObj = authUser;
            resMes.StatusCode = ReturnStatus.Success;
            return Ok(resMes);
        }

        [HttpPost("verifyOtpForPasswordRecovery"), AllowAnonymous]
        public async Task<IActionResult> VerifyOtpForPasswordRecovery(VMUsers user)
        {
            ResponseMessage resMes = _userService.VerifyOtpForPasswordRecovery(user);
            AuthUser? authUser = resMes.ResponseObj as AuthUser;
            if (authUser == null || authUser.UserAutoID == 0)
            {
                resMes.StatusCode = ReturnStatus.Failed;
                return Ok(resMes);
            }
            resMes.ResponseObj = authUser;
            resMes.StatusCode = ReturnStatus.Success;
            return Ok(resMes);
        }
    }
}
