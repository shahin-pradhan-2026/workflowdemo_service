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

    public interface IComplainCategoryRepository
    {
        Task<IEnumerable<ComplainCategory>> GetAll();
        Task<ComplainCategory> GetByID(int id);
        Task<ComplainCategory> Add(ComplainCategory entity);
        Task<ComplainCategory> Update(ComplainCategory entity);
        Task<bool> Delete(int id);
       







    }
}
