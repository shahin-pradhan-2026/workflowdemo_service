using DotNet.ApplicationCore.DTOs;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.Services.Repositories.Interfaces;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Services.Interfaces.Common;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Common;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Repositories.Infrastructure;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Services.Common
{
    //GenericRepository<Users>,
    public class OrganizaionService : IOrganizaionService
    {
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserRepository _userRepository;

        ResponseMessage rm = new ResponseMessage();
        public OrganizaionService(
            IOrganizationRepository organizationRepository,
            IUserRepository userRepository
            )// : base(dotnetContext)
        {
            _organizationRepository = organizationRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<Organization>> GetAll()
        {
            //throw new Exception(string.Format("{0} - {1}", "dont worry with error", StatusCodes.Status402PaymentRequired));
            return await _organizationRepository.GetAll();
        }
        public async Task<Organization> GetByID(int id)
        {
            var response = await _organizationRepository.GetByID(id);
            //throw new Exception(string.Format("{0} - {1}", "dont worry with error", StatusCodes.Status402PaymentRequired));
            return response;
        }
        public async Task<Organization> Add(Organization organization)
        {
            var data = await _organizationRepository.Add(organization);
            return data;
        }
        public async Task<Organization> Update(Organization organization)
        {
            return await _organizationRepository.Update(organization);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _organizationRepository.Delete(id);
            return response;
        }
        public async Task<ResponseMessage> GetInitialData()
        {
            try
            {
                var lstUsers = await _userRepository.GetAll();
                var lstParentOrg = await _organizationRepository.GetAll();
                lstParentOrg = lstParentOrg.Where(x => x.OrganizationID == 1).ToList();

                rm.StatusCode = ReturnStatus.Success;
                rm.ResponseObj = new
                {
                    lstUsers = lstUsers,
                    lstParentOrg = lstParentOrg,
                };
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.StatusCode = ReturnStatus.Failed;
            }
            return rm;
        }

    }
}
