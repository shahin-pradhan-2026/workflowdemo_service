using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Utils;
using DotNet.ApplicationCore.Utils.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.ApplicationCore.DTOs.VM         
{
    public class VMComplainList
    {
        public int ComplainID { get; set; }
        public DateTime? RecordDate { get; set; }
        public int? ComplainCategoryID { get; set; }
        public int? AgentID { get; set; }
        public string BPNumber { get; set; }
        public string NameBangla  {get; set; }

        public string ComplainDetails { get; set; }
        public string CurrentPosition { get; set; }
        public int? MainUnitID { get; set; }
        public string MainUnitName { get; set; }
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
        public VMPIMS_Profile? pimsProfile { get; set; }
        public List<VMPersonReward> Rewards { get; set; }
        public List<VMPersonPunishment> Punishments { get; set; }
        public string ComplainCategory { get; set; }
        public string UserFullName { get; set; }
        public string StatusName { get; set; }
        public string Title { get; set; }

        public int? RequestorId { get; set; }

        public int? SponsorshipTypeId { get; set; }

        public string EventName { get; set; }

        public DateTime? EventDate { get; set; }

        public decimal? RequestedAmount { get; set; }

        public string Purpose { get; set; }

        public string Renarks { get; set; }
    }

    public class VMPersonReward
    {
        public int PersonRewardsID { get; set; }
        public int? ComplainID { get; set; }
        //public string RewardName { get; set; }
        //public decimal? Amount { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public DateTime? RewardDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedBy { get; set; }
    
        public string rewardname { get; set; }
        public string ammount { get; set; }
        public string rewarddate { get; set; }
        public string rewardordernumber { get; set; }
    }
    public class VMPersonPunishment
    {
        public int PersonPunishmentsID { get; set; }
        public int? ComplainID { get; set; }
        //public int? PunishmentTypeID { get; set; }
        //public string PunishmentTypeName { get; set; }
        //public string PunishmentName { get; set; }
        //public decimal? Point { get; set; }
        //public DateTime? OrderDate { get; set; }
        //public DateTime? PunishmentStartDate { get; set; }
        //public DateTime? PunishmentEndDate { get; set; }
        //public string SarokNo { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public int? CreatedBy { get; set; }
        //public int? UpdatedBy { get; set; }
        //public DateTime? UpdatedDate { get; set; }
        public string sarok_no { get; set; }
        public string remarks { get; set; }
        public string type { get; set; }
        public string point { get; set; }
        //public string order_date { get; set; }
        //public string punishment_start_date { get; set; }
        //public string punishment_end_date { get; set; }
        //public string order_by { get; set; }

    }

    public class VMPIMS_Profile
    {
        public int PIMS_ProfileID { get; set; }
        public int? ComplainID { get; set; }
        public string BPNumber { get; set; }
        public DateTime? BPIssueDate { get; set; }
        public string BanglaName { get; set; }
        public string EnglishName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string SpouseName { get; set; }
        public string Sex { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string ReligionName { get; set; }
        public string MaritalStatus { get; set; }
        public string Mobile { get; set; }
        public string AlternativeMobile { get; set; }
        public string EmergencyContactNo { get; set; }
        public string Email { get; set; }
        public string PresentRank { get; set; }
        public string JoiningRank { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? RetirementDate { get; set; }
        public DateTime? DateOfJoiningAtPresentRank { get; set; }
        public string EmployeeStatus { get; set; }
        public string MainUnit { get; set; }
        public int? MainUnitPID { get; set; }
        public string Unit { get; set; }
        public int? UnitPID { get; set; }
        public string SubUnit { get; set; }
        public int? SubUnitPID { get; set; }
        public string SubSubUnit { get; set; }
        public int? SubSubUnitPID { get; set; }
        public string NationalID { get; set; }
        public string EightPassingYear { get; set; }
        public string SSCPassingYear { get; set; }
        public string HSCPassingYear { get; set; }
        public DateTime? TraineeDeclarationDate { get; set; }
        public DateTime? PermanentDeclarationDate { get; set; }
        public string HomeDistrict { get; set; }
        public string PermanentVillage { get; set; }
        public string PermanentPost { get; set; }
        public string PermanentThana { get; set; }
        public string PermanentDistrict { get; set; }
        public string PermanentDivision { get; set; }
        public string PermanentZip { get; set; }
        public string PresentVillage { get; set; }
        public string PresentPost { get; set; }
        public string PresentThana { get; set; }
        public string PresentDistrict { get; set; }
        public string PresentDivision { get; set; }
        public string PresentZip { get; set; }
        public string CurrentPlaceOfPosting { get; set; }
        public string Picture { get; set; }
        public string Signature { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? CreateBy { get; set; }
        public int? UpdateBy { get; set; }
        public string current_place_of_posting { get; set; }
        public string main_unit { get; set; }
        public string bangla_name { get; set; }
        public string present_rank { get; set; }
    }

    }