using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;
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
    public class ComplainController : ControllerBase
    {
        private readonly IComplainService _ComplainService;
        private readonly ILogger<ComplainController> _logger;

        public ComplainController(IComplainService obj, ILogger<ComplainController> logger)
        {
            _ComplainService = obj;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ComplainService.GetAllComplainList();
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
            var response = await _ComplainService.GetByID(id);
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
            var entity = JsonConvert.DeserializeObject<Complain>(rm.RequestObj.ToString());
            var response = await _ComplainService.Add(entity);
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
        [Route("saveComplain")]
        public async Task<IActionResult> SaveComplain(RequestMessage rm)
        {
            try
            {
                ResponseMessage obj = new ResponseMessage();
                var entity = JsonConvert.DeserializeObject<VMComplain>(rm.RequestObj.ToString());
                var response = await _ComplainService.SaveComplain(entity);
                if (response != null)
                {
                    obj.StatusCode = ReturnStatus.Success;
                    //obj.ResponseObj = response;
                }
                else
                {
                    obj.StatusCode = ReturnStatus.Failed;
                }
                return Ok(obj);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        [HttpPost]
        [Route("put")]
        public async Task<IActionResult> Put(RequestMessage rm)
        {
            ResponseMessage obj = new ResponseMessage();
            var entity = JsonConvert.DeserializeObject<VMComplain>(rm.RequestObj.ToString());
            var response = await _ComplainService.Update(entity);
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
            var response = await _ComplainService.Delete(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("getComplainListByID/{id}")]
        public async Task<IActionResult> GetComplainListByID(int id)
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ComplainService.GetComplainListByID(id);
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
        [Route("GetComplainListByFilter")]
        public async Task<IActionResult> GetComplainListByFilter([FromBody] VMComplain entity)
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ComplainService.GetComplainListByFilter(entity);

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


    }
}
