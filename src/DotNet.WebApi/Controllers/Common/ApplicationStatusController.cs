using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Services.Common;
using DotNet.Services.Services.Infrastructure;
using DotNet.Services.Services.Interfaces.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http.Description;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;

namespace DotNet.WebApi.Controllers.Common
{
    // [Authorize]
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationStatusController : ControllerBase
    {
        private readonly IApplicationStatusService _ApplicationStatusService;
        private readonly ILogger<ApplicationStatusController> _logger;

        public ApplicationStatusController(IApplicationStatusService applicationStatusService, ILogger<ApplicationStatusController> logger)
        {
            _ApplicationStatusService = applicationStatusService;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ApplicationStatusService.GetAll();
            if (response != null)
            {
                obj.StatusCode = ReturnStatus.Success;
                obj.ResponseObj = response;
            }
            else
            {
                obj.StatusCode = ReturnStatus.Failed;
            }
            return Ok(obj);
           
        }

        [HttpGet]
        [Route("getByID/{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ApplicationStatusService.GetByID(id);
            if (response != null)
            {
                obj.StatusCode = ReturnStatus.Success;
                obj.ResponseObj = response;
            }
            else
            {
                obj.StatusCode = ReturnStatus.Failed;
            }
            return Ok(obj);
        }


        [HttpPost]
        [Route("save")]
        public async Task<IActionResult> Save(RequestMessage rm)
        {
            ResponseMessage obj = new ResponseMessage();
            var objEn = JsonConvert.DeserializeObject<ApplicationStatus>(rm.RequestObj.ToString());
            var response = await _ApplicationStatusService.Add(objEn);
            if (response != null)
            {
                obj.StatusCode = ReturnStatus.Success;
                obj.ResponseObj = response;
            }
            else
            {
                obj.StatusCode = ReturnStatus.Failed;
            }
            return Ok(obj);
        }

        [HttpPost]
        [Route("put")]
        public async Task<IActionResult> Put(RequestMessage rm)
        {
            ResponseMessage obj = new ResponseMessage();
            var objEn = JsonConvert.DeserializeObject<ApplicationStatus>(rm.RequestObj.ToString());
            var response = await _ApplicationStatusService.Update(objEn);
            if (response != null)
            {
                obj.StatusCode = ReturnStatus.Success;
                obj.ResponseObj = response;
            }
            else
            {
                obj.StatusCode = ReturnStatus.Failed;
            }
            return Ok(obj);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _ApplicationStatusService.Delete(id);
            return Ok(response);
        }
    }
}
