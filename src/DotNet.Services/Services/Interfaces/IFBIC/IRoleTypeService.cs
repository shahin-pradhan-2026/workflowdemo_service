using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.Entities;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Services.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.Services.Services.Interfaces.IFBIC
{
    public interface IRoleTypeService 
    {
        Task<IEnumerable<RoleType>> GetAll();
        Task<RoleType> GetByID(int id);
        Task<RoleType> Add(RoleType entity);
        Task<RoleType> Update(RoleType entity);
        Task<bool> Delete(int id);
        //Task<IEnumerable<UserRole>> UpdateOrder(List<UserRole> oList);
    }
}
