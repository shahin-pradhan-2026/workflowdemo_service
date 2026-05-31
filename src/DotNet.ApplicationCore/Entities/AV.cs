using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities
{
    [Table("AV", Schema = "dbo")]
    public class AV
    {
        [Key]
        public int AVID { get; set; }
        public DateTime AVDt { get; set; }
        public string AVN { get; set; }
        public Boolean? IsForceDownload { get; set; }
        public string AppUrl { get; set; }
        public string ChangeLog { get; set; }

    }
}
