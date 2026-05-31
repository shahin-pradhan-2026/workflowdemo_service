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
    public class ComplainCategoryRepository : IComplainCategoryRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public ComplainCategoryRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ComplainCategory>> GetAll()
        {
            var categories = _context.ComplainCategorys.OrderBy(x => x.ComplainCategoryID).ToList();
            return await Task.FromResult(categories);
        }

        public async Task<ComplainCategory> GetByID(int id)
        {
            var result = _context.ComplainCategorys.SingleOrDefault(x => x.ComplainCategoryID == id);
            return await Task.FromResult(result);
        }

        public async Task<ComplainCategory> Add(ComplainCategory entity)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            _context.ComplainCategorys.Add(entity);
            _context.SaveChanges();

            return await GetByID(entity.ComplainCategoryID);
        }
        public async Task<ComplainCategory> Update(ComplainCategory entity)
        {
            var data = await GetByID(entity.ComplainCategoryID);
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            if (data == null)
            {
                throw new Exception();
            }
            data.ComplainCategoryID = entity.ComplainCategoryID;
            _context.ComplainCategorys.Attach(data);
            _context.Entry(data).State = EntityState.Modified;
            _context.SaveChanges();
            return data;
        }
        public async Task<bool> Delete(int id)
        {
            var data = await GetByID(id);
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

