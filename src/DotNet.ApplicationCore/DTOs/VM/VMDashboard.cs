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
    public class VMDashboard
    {

        public string CrimeCategoryName { get; set; }
        public int? NewComplain { get; set; }
        public int? InAction { get; set; }
        public int? Resolved { get; set; }
        public int? UnImportant { get; set; }
        public int? PendingComplain { get; set; }
        public int? Overdue { get; set; } 
        public int? Fake { get; set; }
        public int? TotalNewComplain { get; set; } 
        public int? TotalInAction { get; set; }
        public int? TotalResolved { get; set; }
        public int? TotalUnImportant { get; set; }
        public int? TotalPendingComplain { get; set; }
        public int? TotalOverdue { get; set; }
        public int? TotalComplain { get; set; }
        public int? TotalFake { get; set; }
        public int? departmentID { get; set; }

        

    }

}