using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Utils;
using DotNet.ApplicationCore.Utils.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.VM         
{
    public class VMComplain
    {
        public int ComplainID { get; set; }
        public DateTime? RecordDate { get; set; }
        public int? ComplainCategoryID { get; set; }
        public int? AgentID { get; set; }
        public string BPNumber { get; set; }
        public string ComplainDetails { get; set; }
        public string CurrentPosition { get; set; }
        public int? MainUnitID { get; set; }
        public string  MainUnitName { get; set; }
        public string PresentUnit { get; set; }
        public string PresentRank { get; set; }
        public bool? IsActionable { get; set; }
        public bool? IsAssigned { get; set; }
        public DateTime? CompleteDate { get; set; }
        public int? Priority { get; set; }
        public int? ComplainNo { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? Status { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        //public List<Attachments> lstAttachment { get; set; }

        public string Title { get; set; }

        public int? RequestorId { get; set; }

        public int? SponsorshipTypeId { get; set; }

        public string EventName { get; set; }

        public DateTime? EventDate { get; set; }

        public decimal? RequestedAmount { get; set; }

        public string Purpose { get; set; }

        public string Renarks { get; set; }

        public int? ApplicationStatusID { get; set; }
    }








}