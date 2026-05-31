using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities
{
    [Table("MainUnits", Schema = "dbo")]
    public class MainUnit
    {
        public int MainUnitID { get; set; }
        public string MainUnitName { get; set; }
        public string UnitDigit { get; set; }
        public int? UnitSL { get; set; }
        public int? RangeID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
