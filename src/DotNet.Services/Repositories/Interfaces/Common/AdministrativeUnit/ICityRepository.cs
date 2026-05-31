using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;

namespace DotNet.Services.Repositories.Interfaces.Common.AdministrativeUnit
{

    public interface ICityRepository //: ICommonRepository<Country>
    {
        Task<IEnumerable<City>> GetAll();
        Task<City> GetByID(int id);
        Task<City> Add(City entity);
        Task<City> Update(City entity);
        Task<bool> Delete(int id);

    }
}
