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
    public class AVService : IAVService
    {
        private readonly IAVRepository _AVRepository;

        ResponseMessage rm = new ResponseMessage();
        public AVService(
            IAVRepository AVRepository
            )// : base(dotnetContext)
        {
            _AVRepository = AVRepository;
        }

        public async Task<IEnumerable<AV>> GetAll()
        {
            return await _AVRepository.GetAll();
        }

        public async Task<AV> GetByID(int id)
        {
            var response = await _AVRepository.GetByID(id);
            return response;
        }
        public async Task<AV> Add(AV obj)
        {
            var data = await _AVRepository.Add(obj);
            return data;
        }
        public async Task<AV> Update(AV obj)
        {
            return await _AVRepository.Update(obj);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _AVRepository.Delete(id);
            return response;
        }
   

    }
}
