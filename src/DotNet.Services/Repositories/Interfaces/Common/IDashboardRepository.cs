using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.DTOs.Common;

namespace DotNet.Services.Repositories.Interfaces.Common
{

    public interface IDashboardRepository //: ICommonRepository<Department>
    {
        Task<IEnumerable<VMDashboard>> GetAll();
        Task<IEnumerable<VMDashboard>> Search(QueryObject queryObject);
        Task<IEnumerable<VMDashboardChartWithArrayList>> GetAllDashboardChart(QueryObject queryObject);
        Task<IEnumerable<VMDashboard>> SearchByComplainReletedInfo(QueryObject queryObject);
    }
}
