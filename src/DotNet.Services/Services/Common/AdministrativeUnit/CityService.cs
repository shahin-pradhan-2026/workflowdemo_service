using DotNet.ApplicationCore.DTOs;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.Services.Repositories.Interfaces;
using DotNet.Services.Services.Interfaces.Common;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Common;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.Services.Repositories.Interfaces.Common.AdministrativeUnit;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.Services.Services.Interfaces.Common.AdministrativeUnit;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;

namespace DotNet.Services.Services.Common.AdministrativeUnit
{
    //GenericRepository<Users>,
    public class CityService : ICityService
    {
        private readonly ICityRepository _cityRepository;

        ResponseMessage rm = new ResponseMessage();
        public CityService(
            ICityRepository CityRepository
            )// : base(dotnetContext)
        {
            _cityRepository = CityRepository;
        }

        public async Task<IEnumerable<City>> GetAll()
        {
            return await _cityRepository.GetAll();
        }
        public async Task<City> GetByID(int id)
        {
            var response = await _cityRepository.GetByID(id);
            return response;
        }
        public async Task<City> Add(City country)
        {
            var data = await _cityRepository.Add(country);
            return data;
        }
        public async Task<City> Update(City country)
        {
            return await _cityRepository.Update(country);
        }
        public async Task<bool> Delete(int id)
        {
            var response = await _cityRepository.Delete(id);
            return response;
        }
       
    }
}
