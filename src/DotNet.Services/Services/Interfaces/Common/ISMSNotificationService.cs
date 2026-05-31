using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.Entities;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.Services.Services.Interfaces.Common
{
    public interface ISMSNotificationService //: ICommonInterface<Department>
    {
        Task<IEnumerable<SMSNotification>> GetAll();
        Task<SMSNotification> GetByID(int id);
        Task<SMSNotification> Add(SMSNotification entity);
        Task<SMSNotification> Update(SMSNotification entity);
        Task<bool> Delete(int id);
    }
}
