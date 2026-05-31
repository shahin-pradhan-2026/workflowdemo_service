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
    public class VMAgentAttendance
    {
        public int AgentAttendanceID { get; set; }
        public int ComplainID { get; set; }
        public int? AgentID { get; set; }
        public string DutyPlace { get; set; }
        public DateTime? FirstAttendanceTime { get; set; }
        public DateTime? SecondAttendanceTime { get; set; }
        public double? FirstLatitude { get; set; }
        public double? FirstLongitude { get; set; }
        public double? SecondLatitude { get; set; }
        public double? SecondLongitude { get; set; }
        public string Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public int? ComplainNo { get; set; }
        public string AgentBPNumber { get; set; }
        public string AgentName { get; set; }


    }

}