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

    public class ComplainService : IComplainService
    {
        private readonly IComplainRepository _complainRepository;

        ResponseMessage rm = new ResponseMessage();
        public ComplainService(
            IComplainRepository complainRepository
            )// : base(dotnetContext)
        {
            _complainRepository = complainRepository;
        }

        public async Task<List<VMComplainList>> GetAllComplainList()
        {
            return await _complainRepository.GetAllComplainList();
        }
        public async Task<VMComplain> SaveComplain(VMComplain vmComplain)
        {
            return await _complainRepository.SaveComplain(vmComplain);
        }

        public async Task<VMComplain> GetByID(int id)
        {
            var response = await _complainRepository.GetByID(id);
            return response;
        }
        public async Task<VMComplain> Add(Complain obj)
        {
            var data = await _complainRepository.Add(obj);
            return data;
        }
        public async Task<VMComplain> Update(VMComplain obj)
        {
            return await _complainRepository.Update(obj);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _complainRepository.Delete(id);
            return response;
        }
        public async Task<VMComplainList> GetComplainListByID(int id)
        {
            return await _complainRepository.GetComplainListByID(id);
        }

        public async Task<VMComplainList> GetComplainListByFilter(VMComplain entity)
        {
            return await _complainRepository.GetComplainListByFilter(entity);
        }

    }
}
