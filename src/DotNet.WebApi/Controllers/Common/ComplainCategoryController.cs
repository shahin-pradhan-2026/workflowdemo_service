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
    // [Authorize
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class ComplainCategoryController : ControllerBase
    {
        private readonly IComplainCategoryService _ComplainCategoryService;
        private readonly ILogger<ComplainCategoryController> _logger;

        public ComplainCategoryController(IComplainCategoryService obj, ILogger<ComplainCategoryController> logger)
        {
            _ComplainCategoryService = obj;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            ResponseMessage obj = new ResponseMessage();
            var response = await _ComplainCategoryService.GetAll();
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
            var response = await _ComplainCategoryService.GetByID(id);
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
            var entity = JsonConvert.DeserializeObject<ComplainCategory>(rm.RequestObj.ToString());
            var response = await _ComplainCategoryService.Add(entity);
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
            var entity = JsonConvert.DeserializeObject<ComplainCategory>(rm.RequestObj.ToString());
            var response = await _ComplainCategoryService.Update(entity);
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
            var response = await _ComplainCategoryService.Delete(id);
            return Ok(response);
        }

      


    }
}
