using DotNet.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.Common
{
    public class QueryObject
    {
        public object RequestObj { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int Designation { get; set; }
        public int AccessRight { get; set; }
        public string BPNumber { get; set; }
        public string ReferenceNo { get; set; }
        public int AppliedPost { get; set; }
        public int UserID { get; set; }
        public int UnitID { get; set; }
        public string ApplicantName { get; set; }
        public int SessionID { get; set; }
        public int UserRoleID { get; set; }
        public int CountryID { get; set; }
        public int OrganizationID { get; set; }
        public int DivisionID { get; set; }
        public int DistrictID { get; set; }
        public int DPZID { get; set; }
        public int MouzaID { get; set; }
        public int DepartmentID { get; set; }
        public int UpazilaCityCorporationID { get; set; }
        public int ThanaID { get; set; }
        public int UnionWardID { get; set; }
        public int VillageAreaID { get; set; }
        public int ParaID { get; set; }
        public int TerritoryID { get; set; }
        public int StatusID { get; set; }
        public string TerritoryName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int ApplicationFileMasterID { get; set; }
        public int ApplicationType { get; set; }
        public bool IsVisited { get; set; }
        public bool IsActive { get; set; }
        public int VisitType { get; set; }
        public int DailyReportID { get; set; }
        public string TrainingCenterIDs { get; set; }
        public int BatchID { get; set; }
        public string TrainingCourseIDs { get; set; }

        public int TrainingSessionID { get; set; }
        public int TrainingCategoryID { get; set; }
        public int TrainingScheduleStatusID { get; set; }
        public int CityID { get; set; }
        public List<Organization> Organizations { get; set; } = new List<Organization>();
        public int? CrimeMainCategoryID { get; set; }
        public int? CrimeSubCategoryID { get; set; }
        public int? AssignedADCID { get; set; }
        public int? AssignedACID { get; set; }
        public int? AssignedIOID { get; set; }
        public int? PageID { get; set; }
        public bool? IsIntelCti { get; set; }
        public int? ComplainStatusID { get; set; }

    }
}
