using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Repositories.Interfaces.Common
{

    public interface ISMSNotificationRepository
    {
        Task<IEnumerable<SMSNotification>> GetAll();
        Task<SMSNotification> GetByID(int id);
        Task<SMSNotification> Add(SMSNotification entity);
        Task<SMSNotification> Update(SMSNotification entity);
        Task<bool> Delete(int id);
    }
}
