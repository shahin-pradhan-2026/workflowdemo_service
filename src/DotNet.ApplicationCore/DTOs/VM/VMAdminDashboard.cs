using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Utils;
using DotNet.ApplicationCore.Utils.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.VM         
{
    public class VMAdminDashboard
    {
        public List<VMAdminDashboardScheduleSummary> AdminDashboardScheduleSummarys { get; set; }
        public List<VMAdminDashboardCourse> AdminDashboardCourses { get; set; }

    }
    public class VMAdminDashboardScheduleSummary
    {
        public int OrganizationID { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationNameBangla { get; set; }
        public int TotalSchedule { get; set; }
        public int ReportInitialized { get; set; }
        public int ReportSubmitted { get; set; }
        public int ReportApproved{ get; set; }
        public int Incedents { get; set; }
    }
    public class VMAdminDashboardCourse
    {
        public int OrganizationID { get; set; }
        public string OrganizationName { get; set; }
        public string OrganizationNameBangla { get; set; }
        public int TrainingCourseID { get; set; }
        public string TrainingCourseName { get; set; }
        public string TrainingCourseNameBangla { get; set; }
    }
}