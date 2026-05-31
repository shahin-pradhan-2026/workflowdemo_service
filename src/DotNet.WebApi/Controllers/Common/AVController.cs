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
    public class AVController : ControllerBase
    {
        private readonly IAVService _AVService;
        private readonly ILogger<AVController> _logger;

        public AVController(IAVService av, ILogger<AVController> logger)
        {
            _AVService = av;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _AVService.GetAll();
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
            var response = await _AVService.GetByID(id);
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
            var av = JsonConvert.DeserializeObject<AV>(rm.RequestObj.ToString());
            var response = await _AVService.Add(av);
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
            var av = JsonConvert.DeserializeObject<AV>(rm.RequestObj.ToString());
            var response = await _AVService.Update(av);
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
            var response = await _AVService.Delete(id);
            return Ok(response);
        }

      


    }
}
