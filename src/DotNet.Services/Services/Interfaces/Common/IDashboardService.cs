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
    public interface IDashboardService //: ICommonInterface<Department>
    {
        Task<IEnumerable<VMDashboard>> GetAll();
        Task<IEnumerable<VMDashboard>> Search(QueryObject queryObject);
        Task<IEnumerable<VMDashboardChartWithArrayList>> GetAllDashboardChart(QueryObject queryObject);
        Task<IEnumerable<VMDashboard>> SearchByComplainReletedInfo(QueryObject queryObject);
    }
}
