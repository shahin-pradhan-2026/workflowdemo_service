using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.Entities;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.Services.Services.Interfaces.Common
{
    public interface IComplainCategoryService
    {
        Task<IEnumerable<ComplainCategory>> GetAll();
        Task<ComplainCategory> GetByID(int id);
        Task<ComplainCategory> Add(ComplainCategory entity);
        Task<ComplainCategory> Update(ComplainCategory entity);
        Task<bool> Delete(int id);
       

    }
}
