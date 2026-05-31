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
    //IGenericRepository<Department>,
    public class SMSNotificationRepository : ISMSNotificationRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public SMSNotificationRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SMSNotification>> GetAll()
        {
            var av = _context.SMSNotifications.OrderBy(x => x.SMSNotificationID).ToList();
            return await Task.FromResult(av);
        }


        public async Task<SMSNotification> GetByID(int id)
        {
            var result = _context.SMSNotifications.SingleOrDefault(x => x.SMSNotificationID == id);
            return await Task.FromResult(result);
        }

        public async Task<SMSNotification> Add(SMSNotification av)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            _context.SMSNotifications.Add(av);
            _context.SaveChanges();

            return await GetByID(av.SMSNotificationID);
        }
        public async Task<SMSNotification> Update(SMSNotification obj)
        {
            var data = await GetByID(obj.SMSNotificationID);
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            if (data == null)
            {
                throw new Exception();
            }
            data.SMSNotificationID = obj.SMSNotificationID;


            _context.SMSNotifications.Attach(data);
            _context.Entry(data).State = EntityState.Modified;
            _context.SaveChanges();
            return data;
        }
        public async Task<bool> Delete(int avID)
        {
            var data = await GetByID(avID);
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

