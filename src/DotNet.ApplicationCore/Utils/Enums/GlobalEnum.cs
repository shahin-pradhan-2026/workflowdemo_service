using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Reflection;
using System.Linq;
using System.ComponentModel;

namespace DotNet.ApplicationCore.Utils.Enums
{
    public class GlobalEnum
    {
        public enum DataSchema
        {
            dbo = 1,
            core = 2,
            com = 3
        }
        public enum ReturnStatus
        {
            Success = 1,
            Failed = -1,
            Duplicate = 2,
            PendingOTPAuthentication = 3,
        }
        public enum PermissionType
        {
            Menu = 1,
            Button = 2,
            Role = 3,
        }
        public enum NotificationType
        {
            All = 0,
            SMS = 1,
            Email = 2,
            Push = 3,
        }
        public enum GeoFenceType
        {
            None = 0,
            All = 1
        }
        public enum GlobalSettingsEnum
        {
            Login_Session_Time = 1,
            SMS_Base_Url = 2,
            Google_Map_Key = 3,
            Application_Migration_Max_Data_Upload = 4
        }
        public enum NotificationAreaEnum
        {
            UserRegistration = 1,
            UserLogin = 2,
            RequestUserID = 3,
            ResponseUserCode = 4,
            RecoverPassword= 5
        }
        public enum OrganizationType
        {
            [Display(Name = "General")]
            General = 1,

            [Display(Name = "In Service")]
            InService = 2,
        }
        public enum AttachmentTypeEnum
        {
            Audio = 1,
            Image = 2,
            Video = 3,
            Map = 4,
            File = 5,
        }
        public enum PermissionEnum
        {
            trainingScheduleEdit = 1,
            trainingScheduleApprove = 2,
        }
        public enum ApplicationStatusEnum
        {
            [Display(Name = "Initialize")]
            Initialize = 1,

            [Display(Name = "Running")]
            Running = 2,

            [Display(Name = "Completed")]
            Completed = 3,
        }
        public enum ReportStatus
        {
            [Display(Name = "Initialize")]
            Initialize = 1,

            //[Display(Name = "Submitted")]
            //Submitted = 2,

            [Display(Name = "Approved")]
            Approved = 3,
        }
        public enum DurationUnit
        {
            [Display(Name = "দিন")]
            Day = 1,

            [Display(Name = "সপ্তাহ")]
            Week = 2,

            [Display(Name = "মাস")]
            Month = 3,

            [Display(Name = "বছর")]
            Year = 4
        }
        public enum CourseType
        {
            [Display(Name = "Basic")]
            Basic = 1,

            [Display(Name = "In Service")]
            InService = 2,

            [Display(Name = "Renewal")]
            Renewal = 3,

            [Display(Name = "Technical")]
            Technical = 4,
        }
        public enum TrainingScheduleStatus
        {

            //[Display(Name = "Initialize")]
            //Initialize = 1,

            [Display(Name = "Approved")]
            Approved = 2,

            //[Display(Name = "Completed")]
            //Completed = 3,
        }

        public enum UserStatus
        {
            Active = 1,
            InActive,
            Blocked,
            deleted
        }
    }
}
