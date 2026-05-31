using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities
{
    [Table("ApplicationStatus", Schema = "dbo")]
    public class ApplicationStatus
    {
        [Key]
        public int ApplicationStatusID { get; set; }
        public string ApplicationStatusName { get; set; }
        public Boolean? IsActive { get; set; }
        public int OrderNo { get; set; }
  

    }
}
