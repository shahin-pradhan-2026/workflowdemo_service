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
using System.Drawing;

namespace DotNet.Services.Repositories.Common
{
    public class DesignationRepository : IDesignationRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public DesignationRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }
        public async Task<IEnumerable<VMDesignation>> GetAll()
        {
            var sSQL = 
            from designation in _context.Designations.ToList()
            join department in _context.Departments on designation.DepartmentID equals department.DepartmentID into gj_department
            from sub_department in gj_department.DefaultIfEmpty()

            select new VMDesignation
            {
                DesignationID = designation.DesignationID,
                DesignationName = designation.DesignationName,
                DesignationNameBangla = designation.DesignationNameBangla,
                IsActive = designation.IsActive,
                OrderNo = designation.OrderNo,
                TrainingScheduleID = 0,
                DepartmentID = sub_department?.DepartmentID ?? 0,
                DepartmentName = sub_department?.DepartmentName ?? string.Empty,
                DepartmentNameBangla = sub_department?.DepartmentNameBangla ?? string.Empty,
            };
            var retList = sSQL.ToList();
            return await Task.FromResult(retList);
        }

        public async Task<Designation> GetByID(int id)
        {
            var result = _context.Designations.SingleOrDefault(x => x.DesignationID == id);
            return await Task.FromResult(result);
        }
        public async Task<Designation> Add(Designation Designation)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            _context.Designations.Add(Designation);
            _context.SaveChanges();

            return await GetByID(Designation.DesignationID);
        }
        public async Task<Designation> Update(Designation designation)
        {
            var data = await GetByID(designation.DesignationID);
            if (data == null)
            {
                throw new Exception();
            }
            data.DesignationName = designation.DesignationName;
            data.DesignationNameBangla = designation.DesignationNameBangla;
            data.DepartmentID = designation.DepartmentID;
            data.IsActive = designation.IsActive;
            data.OrderNo = designation.OrderNo;

            _context.Designations.Attach(data);
            _context.Entry(data).State = EntityState.Modified;
            _context.SaveChanges();
            return data;
        }
        public async Task<bool> Delete(int DesignationID)
        {
            var data = await GetByID(DesignationID);
            if (data != null)
            {
                _context.Entry(data).State = EntityState.Deleted;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}

