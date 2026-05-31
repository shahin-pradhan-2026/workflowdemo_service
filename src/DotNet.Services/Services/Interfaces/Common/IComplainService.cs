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
    public interface IComplainService 
    {
        Task<List<VMComplainList>> GetAllComplainList();
        Task<VMComplain> GetByID(int id);
        Task<VMComplain> Add(Complain obj);
        Task<VMComplain> Update(VMComplain obj);
        Task<bool> Delete(int id);
        Task<VMComplain> SaveComplain(VMComplain vmComplain);
        Task<VMComplainList> GetComplainListByID(int id);
        Task<VMComplainList> GetComplainListByFilter(VMComplain entity);


    }
}
