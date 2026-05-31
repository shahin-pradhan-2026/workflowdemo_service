using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Repositories.Interfaces.Common
{

    public interface IApplicationStatusRepository
    {
     
        Task<IEnumerable<ApplicationStatus>> GetAll();
        Task<ApplicationStatus> GetByID(int id);
        Task<ApplicationStatus> Add(ApplicationStatus objEntity);
        Task<ApplicationStatus> Update(ApplicationStatus objEntity);
        Task<bool> Delete(int id);
       







    }
}
