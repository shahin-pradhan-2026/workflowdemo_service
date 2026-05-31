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
    public interface IAVService //: ICommonInterface<Department>
    {
        Task<IEnumerable<AV>> GetAll();
        Task<AV> GetByID(int id);
        Task<AV> Add(AV entity);
        Task<AV> Update(AV entity);
        Task<bool> Delete(int id);
       

    }
}
