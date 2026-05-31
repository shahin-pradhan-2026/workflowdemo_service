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
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using DotNet.ApplicationCore.DTOs.VM;
using System.Collections;


namespace DotNet.Services.Repositories.Common 
{
 
    public class ApplicationStatusRepository : IApplicationStatusRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public ApplicationStatusRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ApplicationStatus>> GetAll()
        {
            var objEn = _context.ApplicationStatuss.OrderBy(x => x.ApplicationStatusID).ToList();
            return await Task.FromResult(objEn);
        }


        public async Task<ApplicationStatus> GetByID(int id)
        {
            var result = _context.ApplicationStatuss.SingleOrDefault(x => x.ApplicationStatusID == id);
            return await Task.FromResult(result);
        }

        public async Task<ApplicationStatus> Add(ApplicationStatus objEn)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            _context.ApplicationStatuss.Add(objEn);
            _context.SaveChanges();

            return await GetByID(objEn.ApplicationStatusID);
        }
        public async Task<ApplicationStatus> Update(ApplicationStatus objEn)
        {
            var data = await GetByID(objEn.ApplicationStatusID);
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            if (data == null)
            {
                throw new Exception();
            }
            data.ApplicationStatusID = objEn.ApplicationStatusID;


            _context.ApplicationStatuss.Attach(data);
            _context.Entry(data).State = EntityState.Modified;
            _context.SaveChanges();
            return data;
        }
        public async Task<bool> Delete(int Id)
        {
            var data = await GetByID(Id);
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

