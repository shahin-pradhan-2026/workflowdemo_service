using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DotNet.ApplicationCore.DTOs
{
    public class CreateUserRequest
    {
        [Required]
        [StringLength(30, MinimumLength = 3)]
        public string UserFullName { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class UpdateUserRequest : CreateUserRequest
    {
        [StringLength(30, MinimumLength = 3)]
        public int MobileNo { get; set; }
    }

    public class UserResponse
    {
        public string UserID { get; set; }
        public string UserFullName { get; set; }
        public string Password { get; set; }
        public int MobileNo { get; set; }
    }
    public class AuthUser
    {
        public int UserAutoID { get; set; }
        public string UserID { get; set; }
        public int UserTypeID { get; set; }
        public int OrganizationID { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationNameBangla { get; set; }
        public int DesignationID { get; set; }
        public string UserFullName { get; set; }
        public int UserRoleID { get; set; }
        public TokenResult TokenResult { get; set; }
        public List<PermissionDTO>? Permissions { get; set; }
        public List<GlobalSetting>? GlobalSettings { get; set; }
        public string Password { get; set; }
        public byte[] UserImage { get; set; }

        public int TrainingSessionID { get; set; }
        public string TrainingSessionName { get; set; }
        public string TrainingSessionNameBangla { get; set; }
        public int? DepartmentID { get; set; }
        public int ComplainerID { get; set; }
        public string AccountType { get; set; }
        public string AccountID { get; set; }
        public string ComplainerName { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public string Mobile { get; set; }

        public bool? IsActive { get; set; }
        public int? Age { get; set; }
        public string Address { get; set; }
        public int? MainAreaType { get; set; }
        public int? MainAreaID { get; set; }
        public int? AreaID { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string EmailID { get; set; }
        public string DeviceID { get; set; }
        public string IME { get; set; }
        public string PublicIP { get; set; }
        public string PrivateIP { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string OS { get; set; }
        //public string MAC { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int? ThanaID { get; set; }
        //public bool? IsOTPAuthenticatedDone { get; set; }

    }
}