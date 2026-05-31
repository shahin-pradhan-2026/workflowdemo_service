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
    public class ComplainCategoryService : IComplainCategoryService
    {
        private readonly IComplainCategoryRepository _complainCategoryRepository;

        ResponseMessage rm = new ResponseMessage();
        public ComplainCategoryService(
            IComplainCategoryRepository complainCategoryRepository
            )// : base(dotnetContext)
        {
            _complainCategoryRepository = complainCategoryRepository;
        }

        public async Task<IEnumerable<ComplainCategory>> GetAll()
        {
            return await _complainCategoryRepository.GetAll();
        }

        public async Task<ComplainCategory> GetByID(int id)
        {
            var response = await _complainCategoryRepository.GetByID(id);
            return response;
        }
        public async Task<ComplainCategory> Add(ComplainCategory obj)
        {
            var data = await _complainCategoryRepository.Add(obj);
            return data;
        }
        public async Task<ComplainCategory> Update(ComplainCategory obj)
        {
            return await _complainCategoryRepository.Update(obj);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _complainCategoryRepository.Delete(id);
            return response;
        }
   

    }
}
