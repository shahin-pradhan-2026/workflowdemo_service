using DotNet.ApplicationCore.DTOs;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.Services.Repositories.Interfaces;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Services.Interfaces.Common;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Repositories.Common;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.ApplicationCore.DTOs.Common;
using Newtonsoft.Json;
using DotNet.ApplicationCore.DTOs.VM;

namespace DotNet.Services.Services.Common
{
    //GenericRepository<Users>,
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _DashboardRepository;

        ResponseMessage rm = new ResponseMessage();
        public DashboardService(
            IDashboardRepository DashboardRepository
            )// : base(dotnetContext)
        {
            _DashboardRepository = DashboardRepository;
        }

        public async Task<IEnumerable<VMDashboard>> GetAll()
        {
            return await _DashboardRepository.GetAll();
        }
        public async Task<IEnumerable<VMDashboard>> Search(QueryObject queryObject)
        {
            var data = await _DashboardRepository.Search(queryObject);
            return data;
        }
      
        public async Task<IEnumerable<VMDashboardChartWithArrayList>> GetAllDashboardChart(QueryObject queryObject)
        {
            var data = await _DashboardRepository.GetAllDashboardChart(queryObject);

            return data.ToList();
        }
        public async Task<IEnumerable<VMDashboard>> SearchByComplainReletedInfo(QueryObject queryObject)
        {
            var data = await _DashboardRepository.SearchByComplainReletedInfo(queryObject);
            return data;
        }

       


    }
}
