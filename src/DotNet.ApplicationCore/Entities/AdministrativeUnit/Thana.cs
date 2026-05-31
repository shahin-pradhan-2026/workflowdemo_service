using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities.AdministrativeUnit
{
    [Table("Thana", Schema = "dbo")]
    public class Thana
    {
        [Key]
        public int ThanaID { get; set; }
        public string ThanaName { get; set; }
        public string ThanaNameBangla { get; set; }
        public  int? DistrictID { get; set; }
        public int? DivisionID { get; set; }
        public string ThanaCode { get; set; }
        public int? CityID { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}