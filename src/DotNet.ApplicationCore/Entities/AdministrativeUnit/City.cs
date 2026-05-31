using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities.AdministrativeUnit
{
    [Table("City", Schema = "dbo")]
    public class City
    {
        [Key]
        public int CityID { get; set; }
        public string CityName { get; set; }
        public string CityNameBn { get; set; }
        public int OrderNo { get; set; }
        public Boolean IsActive { get; set; }

    }
}