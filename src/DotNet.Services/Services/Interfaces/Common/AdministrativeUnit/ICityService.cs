using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.Services.Services.Interfaces.Common.AdministrativeUnit
{
    public interface ICityService //: ICommonInterface<Country>
    {
        Task<IEnumerable<City>> GetAll();
        Task<City> GetByID(int id);
        Task<City> Add(City entity);
        Task<City> Update(City entity);
        Task<bool> Delete(int id);

    }
}
