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

    public interface IAVRepository
    {
        //Task<IEnumerable<CategoryChangeRequest>> GetAll();
        Task<IEnumerable<AV>> GetAll();
        Task<AV> GetByID(int id);
        Task<AV> Add(AV entity);
        Task<AV> Update(AV entity);
        Task<bool> Delete(int id);
       







    }
}
