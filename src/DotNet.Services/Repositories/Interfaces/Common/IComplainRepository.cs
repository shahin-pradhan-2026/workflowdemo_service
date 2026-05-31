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

    public interface IComplainRepository
    {
        Task<List<VMComplainList>> GetAllComplainList();
        Task<VMComplain> GetByID(int id);
        Task<VMComplain> Add(Complain entity);
        Task<VMComplain> Update(VMComplain entity);
        Task<bool> Delete(int id);
        Task<VMComplain> SaveComplain(VMComplain vmComplain);
        Task<VMComplainList?> GetComplainListByID(int id);
        Task<VMComplainList> GetComplainListByFilter(VMComplain entity);

    }
}
