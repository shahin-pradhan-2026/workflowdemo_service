using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities
{
    [Table("ComplainCategory", Schema = "dbo")]
    public class ComplainCategory
    {
        [Key]
        public int ComplainCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string CategoryNameBn { get; set; }
        public int? CategorySL { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
