using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.Utils.Helper;
using DotNet.Infrastructure.Persistence.Contexts;
using AutoMapper;
using DotNet.Services.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.DTOs.VM;
using Microsoft.Extensions.Configuration;
using DotNet.ApplicationCore.DTOs.Common;

using DotNet.ApplicationCore.Entities;

using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using System.Data.Entity.Core.Metadata.Edm;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System.Security.Policy;

namespace DotNet.Services.Repositories
{
    public class AdminDashboardRepository : IAdminDashboardRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;


        public AdminDashboardRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper,
            IConfiguration configuration
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _configuration = configuration;
        }
        public async Task<VMAdminDashboard> GetAdminDashboard(QueryObject queryObject)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
            var organization = _context.Organizations.SingleOrDefault(x => x.OrganizationID == organizationID);

            #region initialize
            VMAdminDashboard adminDashboard = new VMAdminDashboard();


            #endregion

            return await Task.FromResult(adminDashboard);
        }
        //public async Task<List<VMAdminDashboardFileUserWise>> GetFileListByFileType(int type)
        //{
        //    int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
        //    List<VMAdminDashboardFileUserWise> oList = new List<VMAdminDashboardFileUserWise>();
        //    var lstUser = _context.Users.Where(x => x.OrganizationID == organizationID).ToList();
        //    var lstDepartment = _context.Departments.ToList();
        //    List<ApplicationFileMaster> lstFileMaster = _context.ApplicationFileMasters.ToList();
        //    if (type > 0)
        //    {
        //        lstFileMaster = lstFileMaster.Where(x => (int)x.ApplicationType == type).ToList();
        //    }
        //    IEnumerable<string> fileIDs = lstFileMaster.Select(x => x.ApplicationFileMasterID.ToString()).ToList();
        //    var lstMap = _context.ApplicationFileUserMaps.Where(x => fileIDs.Contains(x.ApplicationFileMasterID.ToString()) && x.IsActive == true).ToList();

        //    foreach (Users user in lstUser)
        //    {
        //        VMAdminDashboardFileUserWise data = new VMAdminDashboardFileUserWise();
        //        data.UserID = user.UserAutoID;
        //        data.UserFullName = user.UserFullName;
        //        var dept = lstDepartment.SingleOrDefault(x => x.DepartmentID == user.DepartmentID);
        //        if (dept != null)
        //        {
        //            data.DepartmentID = dept.DepartmentID;
        //            data.DepartmentName = dept.DepartmentName;
        //        }
        //        var totalList = lstMap.Where(x => x.UserID == user.UserAutoID).ToList();
        //        data.TotalFile = totalList.Count;

        //        IEnumerable<string> userFileIDs = totalList.Select(x => x.ApplicationFileMasterID.ToString()).ToList();
        //        var visitedList = lstFileMaster.Where(x => userFileIDs.Contains(x.ApplicationFileMasterID.ToString()) && x.IsVisited == true).ToList();

        //        data.Visited = visitedList.Count;
        //        oList.Add(data);
        //    }


        //    return await Task.FromResult(oList);
        //}
        //public async Task<List<VMAdminDashboardFileListUserWise>> GetFileListByTypeVisitedUser(QueryObject queryObject)
        //{
        //    int organizationID = await _httpContextAccessor.HttpContext.User.GetOrginzationIdFromClaimIdentity();
        //    List<VMAdminDashboardFileListUserWise> oList = new List<VMAdminDashboardFileListUserWise>();
        //    List<ApplicationFileMaster> lstFileMaster = _context.ApplicationFileMasters.ToList();
        //    if (queryObject.ApplicationType > 0)
        //    {
        //        lstFileMaster = _context.ApplicationFileMasters.Where(x => (int)x.ApplicationType == queryObject.ApplicationType).ToList();
        //    }

        //    if (queryObject.IsVisited == true)
        //    {
        //        lstFileMaster = lstFileMaster.Where(x => x.IsVisited == true).ToList();
        //    }
        //    if (queryObject.IsVisited == false)
        //    {
        //        lstFileMaster = lstFileMaster.Where(x => x.IsVisited == false).ToList();
        //    }

        //    IEnumerable<string> fileIDs = lstFileMaster.Select(x => x.ApplicationFileMasterID.ToString()).ToList();
        //    var lstMap = _context.ApplicationFileUserMaps.Where(x => fileIDs.Contains(x.ApplicationFileMasterID.ToString()) && x.UserID == queryObject.UserID).ToList();

        //    var query =
        //        from file in lstFileMaster
        //        join map in lstMap on file.ApplicationFileMasterID equals map.ApplicationFileMasterID
        //        join thana in _context.Thanas.ToList() on file.ThanaID equals thana.ThanaID
        //        join mouza in _context.Mouzas.ToList() on file.MouzaID equals mouza.MouzaID

        //        select new VMAdminDashboardFileListUserWise
        //        {
        //            RefNo = file.RefNo,
        //            ApplicantName = file.ApplicantName,
        //            ThanaID = file.ThanaID,
        //            ThanaName = thana.ThanaName,
        //            MouzaID = file.MouzaID,
        //            MouzaName = mouza.MouzaName,
        //            IsVisited = file.IsVisited,
        //            AssignDate = map.AssignDate,
        //            TargetDate = map.TargetDate,
        //            VisitDate = map.InvestigationDate.Value
        //        };
        //    oList = query.ToList();
        //    return await Task.FromResult(oList);
        //}
    }
}

