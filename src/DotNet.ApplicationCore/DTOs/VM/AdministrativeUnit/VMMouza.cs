using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit
{
    public class VMMouza
    {
        public int MouzaID { get; set; }
        public string MouzaName { get; set; }
        public string MouzaNameBangla { get; set; }
        public int ThanaID { get; set; }
        public int DPZID { get; set; }
        public int SLNo { get; set; }
        public bool IsActive { get; set; }
        public string MouzaDetails { get; set; }
        public string ThanaName { get; set; }
        public string ThanaNameBangla { get; set; }
        public string DPZName { get; set; }
        public string DPZNameBangla { get; set; }
        public int? ClientThanaID { get; set; }
        public int? ClientMouzeID { get; set; }
    }
}
