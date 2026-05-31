using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.Entities.AdministrativeUnit
{
    [Table("Mouzas", Schema = "com")]
    public class Mouza
    {
        [Key]
        public int MouzaID { get; set; }
        public string MouzaName { get; set; }
        public string MouzaNameBangla { get; set; }
        public int ThanaID { get; set; }
        public int DPZID { get; set; }
        public int SLNo { get; set; }
        public bool IsActive { get; set; }
        public string MouzaDetails { get; set; }
        public int? ClientThanaID { get; set; }
        public int? ClientMouzeID { get; set; }
    }
}