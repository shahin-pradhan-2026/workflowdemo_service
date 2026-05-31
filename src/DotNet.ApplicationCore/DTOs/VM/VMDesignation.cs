using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.VM
{
    public class VMDesignation
    {
        public int DesignationID { get; set; }
        public string DesignationName { get; set; }
        public string DesignationNameBangla { get; set; }
        public bool IsActive { get; set; }
        public int OrderNo { get; set; }
        public int TrainingScheduleRankMapID { get; set; }
        public int TrainingScheduleID { get; set; }
        public int RankID { get; set; }
        public int? DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentNameBangla { get; set; }
        public string DepartmentDesignationNameBangla
        {
            get
            {
                return DesignationNameBangla + "(" + DepartmentNameBangla + ")";
            }
        }
    }
}
