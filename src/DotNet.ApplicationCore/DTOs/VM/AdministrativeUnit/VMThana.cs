using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit
{
    public class VMThana
    {
        public int ThanaID { get; set; }
        public string ThanaCode { get; set; }
        public string ThanaName { get; set; }
        public string ThanaNameBangla { get; set; }
        public int? GeoFenceID { get; set; }
        public UpazilaCityCorporationThanaMap? UpazilaCityCorporationThanaMap { get; set; }
        public OrganizationThanaMap? OrganizationThanaMap { get; set; }
        public string UpazilaCityCorporationName { get; set; }
        public int OrderNo { get; set; }
        public bool IsChecked { get; set; }
        public int? DistrictID { get; set; }
        public string DistrictName { get; set; }
        public int? DivisionID { get; set; }
        public string DivisionName { get; set; }
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public int UpazilaCityCorporationID { get; set; }
        public int DPZID { get; set; }
        public string DPZName{ get; set; }
        public int? CityID { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
