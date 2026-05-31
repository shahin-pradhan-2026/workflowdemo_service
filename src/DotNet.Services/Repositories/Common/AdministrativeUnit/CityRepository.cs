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
using System.Diagnostics.Metrics;
using System.Security.Policy;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using DotNet.Services.Repositories.Interfaces.Common.AdministrativeUnit;

namespace DotNet.Services.Repositories.Common.AdministrativeUnit
{
    //IGenericRepository<Country>,
    public class CityRepository : ICityRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;

        public CityRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
        }
        //private VMCountry MapObject(Country obj)
        //{
        //    VMCountry country = new VMCountry();
        //    country.CountryID = obj.CountryID;
        //    country.CountryCode = obj.CountryCode;
        //    country.CountryName = obj.CountryName;
        //    country.CountryNameBangla = obj.CountryNameBangla;
        //    country.GeoFenceID = obj.GeoFenceID;
        //    return country;
        //}
        public async Task<IEnumerable<City>> GetAll()
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            var dbList = _context.Citys.ToList();
            return await Task.FromResult(dbList);
 
        }
        public async Task<City> GetByID(int id)
        {
            var result = _context.Citys.SingleOrDefault(x => x.CityID == id);
            return await Task.FromResult(result);

        }
        public async Task<City> Add(City city)
        {
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            City saveCity = new City();
            saveCity.CityName = city.CityName;
            saveCity.CityNameBn = city.CityNameBn;
            saveCity.OrderNo = 1;
            saveCity.IsActive = true;
            _context.Citys.Add(saveCity);
            _context.SaveChanges();

            return await GetByID(saveCity.CityID);
        }
        public async Task<City> Update(City city)
        {
            var data = _context.Citys.SingleOrDefault(x => x.CityID == city.CityID);
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

            if (data == null)
            {
                throw new Exception();
            }
            data.CityName = city.CityName;
            data.CityNameBn = city.CityNameBn;
         

            _context.Citys.Attach(data);
            _context.Entry(data).State = EntityState.Modified;
            _context.SaveChanges();

            return await GetByID(city.CityID);
        }
        public async Task<bool> Delete(int cityID)
        {
            var data = await GetByID(cityID);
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

