using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities
{
    [Table("ComplainTrackingStage", Schema = "dbo")]
    public class ComplainTrackingStage
    {
        [Key]
        public int ComplainTrackingStageID { get; set; }
        public string TrackingLevel { get; set; }
        public string StageName { get; set; }
        public int? OrderSL { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

    }
}
