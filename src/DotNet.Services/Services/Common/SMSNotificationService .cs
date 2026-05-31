using DotNet.ApplicationCore.DTOs;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.Services.Repositories.Interfaces;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Services.Interfaces.Common;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Common;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using Newtonsoft.Json;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Services.Common
{
    //GenericRepository<Users>,
    public class SMSNotificationService : ISMSNotificationService
    {
        private readonly ISMSNotificationRepository _SMSNotificationRepository;

        ResponseMessage rm = new ResponseMessage();
        public SMSNotificationService(
            ISMSNotificationRepository smsNotificationRepository
            )// : base(dotnetContext)
        {
            _SMSNotificationRepository = smsNotificationRepository;
        }

        public async Task<IEnumerable<SMSNotification>> GetAll()
        {
            return await _SMSNotificationRepository.GetAll();
        }

        public async Task<SMSNotification> GetByID(int id)
        {
            var response = await _SMSNotificationRepository.GetByID(id);
            return response;
        }
        public async Task<SMSNotification> Add(SMSNotification av)
        {
            var data = await _SMSNotificationRepository.Add(av);
            return data;
        }
        public async Task<SMSNotification> Update(SMSNotification av)
        {
            return await _SMSNotificationRepository.Update(av);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _SMSNotificationRepository.Delete(id);
            return response;
        }
   

    }
}
