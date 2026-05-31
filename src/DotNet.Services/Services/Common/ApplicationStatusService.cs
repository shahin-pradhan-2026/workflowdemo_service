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
    public class ApplicationStatusService : IApplicationStatusService
    {
        private readonly IApplicationStatusRepository _ApplicationStausRepository;

        ResponseMessage rm = new ResponseMessage();
        public ApplicationStatusService(
            IApplicationStatusRepository ApplicationStausRepository
            )// : base(dotnetContext)
        {
            _ApplicationStausRepository = ApplicationStausRepository;
        }

        public async Task<IEnumerable<ApplicationStatus>> GetAll()
        {
            return await _ApplicationStausRepository.GetAll();
        }

        public async Task<ApplicationStatus> GetByID(int id)
        {
            var response = await _ApplicationStausRepository.GetByID(id);
            return response;
        }
        public async Task<ApplicationStatus> Add(ApplicationStatus objEntity)
        {
            var data = await _ApplicationStausRepository.Add(objEntity);
            return data;
        }
        public async Task<ApplicationStatus> Update(ApplicationStatus objEntity)
        {
            return await _ApplicationStausRepository.Update(objEntity);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _ApplicationStausRepository.Delete(id);
            return response;
        }
   

    }
}
