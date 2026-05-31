
using DotNet.ApplicationCore.DTOs;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.Utils.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNet.Infrastructure.Persistence.Contexts;
using AutoMapper;
using DotNet.ApplicationCore.Entities;
using Microsoft.Extensions.Logging;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.Services.Repositories.Interfaces;
using DotNet.ApplicationCore.Utils.Enums;
using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.DTOs.VM;
using System.Data.Entity;
using System.ComponentModel;
using DotNet.ApplicationCore.DTOs.Common;
using System.Collections;

namespace DotNet.Services.Repositories.Common
{
    //IGenericRepository<Department>,
    public class DashboardRepository : IDashboardRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public DashboardRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }
        public async Task<IEnumerable<VMDashboard>> GetAll()
        {

            var userRoleId = await _httpContextAccessor.HttpContext.User.GetRoleIdFromClaimIdentity();
           
            try
            {
                int totalNewComplain = 0;
                int totalInAction = 0;
                int totalSolvedComplain = 0;
                int totalPendingComplain = 0;
                int totalUnImportant = 0;
                int totalOverDue = 0;
                int totalFake = 0;
                var pageNumber = 1;
                var pageSize = 100;

                // Call the stored procedure with parameters
                var dataList =  _context.Set<VMDashboard>()
                    .FromSqlRaw("EXEC [dbo].[SP_Get_Dashboard_Summary_Test] @PageNumber={0}, @PageSize={1},@AccessRight={2}", pageNumber, pageSize, userRoleId)
                    .ToList();
                foreach (var item in dataList)
                {
                    totalNewComplain += item.NewComplain.Value;
                    totalInAction += item.InAction.Value;
                    totalSolvedComplain += item.Resolved.Value;
                    totalPendingComplain += item.PendingComplain.Value;
                    totalOverDue += item.Overdue.Value;
                    totalFake += item.Fake.Value;
                    totalUnImportant += item.UnImportant.Value;

                }
                dataList[0].TotalNewComplain = totalNewComplain;
                dataList[0].TotalInAction = totalInAction;
                dataList[0].TotalResolved = totalSolvedComplain;
                dataList[0].TotalPendingComplain = totalPendingComplain;
                dataList[0].TotalOverdue = totalOverDue;
                dataList[0].TotalFake = totalFake;
                dataList[0].TotalUnImportant = totalUnImportant;
                dataList[0].TotalComplain = totalNewComplain + totalInAction + totalSolvedComplain + totalPendingComplain + totalOverDue + totalFake+ totalUnImportant;
                return dataList;
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        public async Task<IEnumerable<VMDashboard>> Search(QueryObject queryObject)
        {
            try
            {
                int departmentID = 0;
                int accessRight = 0;
                int totalNewComplain = 0;
                int totalInAction = 0;
                int totalSolvedComplain = 0;
                int totalPendingComplain = 0;
                int totalUnImportant = 0;
                int totalOverDue = 0;
                int totalFake = 0;
                departmentID = queryObject.DepartmentID;
             
                accessRight = queryObject.UserRoleID;
               
               
                var dataList = _context.Set<VMDashboard>()
                    .FromSqlRaw("EXEC [dbo].[SP_Get_Dashboard_Summary_JC] @AccessRight={0},@DepartmentID ={1}",accessRight, departmentID)
                    .ToList();
                foreach (var item in dataList)
                {
                    totalNewComplain += item.NewComplain.Value;
                    totalInAction += item.InAction.Value;
                    totalSolvedComplain += item.Resolved.Value;
                    totalPendingComplain += item.PendingComplain.Value;
                    totalOverDue += item.Overdue.Value;
                    totalFake += item.Fake.Value;
                    totalUnImportant += item.UnImportant.Value;

                }
                if (dataList.Count() > 0)
                {
                    dataList[0].TotalNewComplain = totalNewComplain;
                    dataList[0].TotalInAction = totalInAction;
                    dataList[0].TotalResolved = totalSolvedComplain;
                    dataList[0].TotalPendingComplain = totalPendingComplain;
                    dataList[0].TotalOverdue = totalOverDue;
                    dataList[0].TotalFake = totalFake;
                    dataList[0].TotalUnImportant = totalUnImportant;
                    dataList[0].TotalComplain = totalNewComplain + totalInAction + totalSolvedComplain + totalPendingComplain + totalOverDue + totalFake + totalUnImportant;
                }

                return dataList;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public async Task<IEnumerable<VMDashboard>> SearchByComplainReletedInfo(QueryObject queryObject)
        {
            try
            {
                int departmentID = 0;
                var pageNumber = 1;
                var pageSize = 100;
                int accessRight = 0;
                int totalNewComplain = 0;
                int totalInAction = 0;
                int totalSolvedComplain = 0;
                int totalPendingComplain = 0;
                int totalUnImportant = 0;
                int totalOverDue = 0;
                int totalFake = 0;
                departmentID = queryObject.DepartmentID;

                accessRight = queryObject.UserRoleID;

                // Call the stored procedure with parameters
                var dataList = _context.Set<VMDashboard>()
                    .FromSqlRaw("EXEC [dbo].[SP_Get_Dashboard_Summary] @PageNumber={0}, @PageSize={1},@AccessRight={2},@DepartmentID ={3},@UserID ={4}", pageNumber, pageSize, accessRight, departmentID, queryObject.UserID)
                    .ToList();
                foreach (var item in dataList)
                {
                    totalNewComplain += item.NewComplain.Value;
                    totalInAction += item.InAction.Value;
                    totalSolvedComplain += item.Resolved.Value;
                    totalPendingComplain += item.PendingComplain.Value;
                    totalOverDue += item.Overdue.Value;
                    totalFake += item.Fake.Value;
                    totalUnImportant += item.UnImportant.Value;

                }
                if (dataList.Count() > 0)
                {
                    dataList[0].TotalNewComplain = totalNewComplain;
                    dataList[0].TotalInAction = totalInAction;
                    dataList[0].TotalResolved = totalSolvedComplain;
                    dataList[0].TotalPendingComplain = totalPendingComplain;
                    dataList[0].TotalOverdue = totalOverDue;
                    dataList[0].TotalFake = totalFake;
                    dataList[0].TotalUnImportant = totalUnImportant;
                    dataList[0].TotalComplain = totalNewComplain + totalInAction + totalSolvedComplain + totalPendingComplain + totalOverDue + totalFake + totalUnImportant;
                }

                return dataList;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        //public async Task<IEnumerable<VMDashboardChart>> GetAllDashboardChart (QueryObject queryObject)
        //{
        //    try
        //    {
        //        int departmentID = 0;
        //        int accessRight = 0;

        //        if (queryObject.UserRoleID == 1)//Admin
        //        {
        //            departmentID = departmentID;
        //        }
        //        else { departmentID = queryObject.DepartmentID; }

        //        accessRight = queryObject.UserRoleID;

        //        // Call the stored procedure with parameters
        //        var dataList = _context.Set<VMDashboardChart>()
        //            .FromSqlRaw("EXEC [dbo].[SP_Get_Dashboard_Chart_Summary_Test] @AccessRight={0},@DepartmentID ={1}",accessRight, departmentID)
        //            .ToList();



        //        return dataList;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
        public async Task<IEnumerable<VMDashboardChartWithArrayList>> GetAllDashboardChart(QueryObject queryObject)
        {
            try
            {
                int departmentID = 0;
                int accessRight = 0;

                if (queryObject.UserRoleID == 1)//Admin
                {
                    departmentID = departmentID;
                }
                else { departmentID = queryObject.DepartmentID; }

                accessRight = queryObject.UserRoleID;

                // Call the stored procedure with parameters
                var dataList = _context.Set<VMDashboardChart>()
                    .FromSqlRaw("EXEC [dbo].[SP_Get_Dashboard_Chart_Summary_Test] @AccessRight={0},@DepartmentID ={1}", accessRight, departmentID)
                    .ToList();

                // Project the data to a new collection containing Name, Data, and DataValues
                var result = dataList.Select(item => new VMDashboardChartWithArrayList
                {
                    Name = item.Name,
                    Data = item.Data,
                    Color = item.ColorCode,
                    //DataValuesArrayList = new ArrayList(item.DataValues.Split(','))
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    


    }
}

