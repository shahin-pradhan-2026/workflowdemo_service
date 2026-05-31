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
    public class VMDCategoryChangeRequest
    {

        public int CategoryChangeRequestID { get; set; }
        public int? ComplainID { get; set; }
        public int? CategoryID { get; set; }
        public int? SubCategoryID { get; set; }
        public int? ReqCategoryID { get; set; }
        public int? ReqSubCategoryID { get; set; }
        public int? ChangeRequestBy { get; set; }
        public DateTime? RequestDate { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string ComplainDetials { get; set; }
        public string PreviousCategoryName {  get; set; }
        public string PreviousCategoryNameBn { get; set; }
        public string PreviousSubCategoryName { get; set; }
        public string PreviousSubCategoryNameBn { get; set; }
        public string RequestByName { get;set; }
        public string RequestByNameBn { get; set; }
        public string RequestFromDepartmentName { get; set; }
        public string RequestFromDepartmentNameBn { get; set; }
        public int? DepartmentID { get; set; }
        public string RequestStatus { get; set;}
        public string RequestedCategoryName { get; set; }
        public string RequestedCategoryNameBn { get; set; }
        public string RequestedSubCategoryName { get; set; }
        public string RequestedSubCategoryNameBn { get; set; }
        public string ComplainNo { get; set; }


    }

}