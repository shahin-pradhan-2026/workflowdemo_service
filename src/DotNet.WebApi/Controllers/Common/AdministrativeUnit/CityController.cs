using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using DotNet.Services.Services.Common;
using DotNet.Services.Services.Interfaces.Common.AdministrativeUnit;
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

namespace DotNet.WebApi.Controllers.Common.AdministrativeUnit
{
    //[Authorize]
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;
        private readonly ILogger<CityController> _logger;

        public CityController(ICityService cityService, ILogger<CityController> logger)
        {
            _cityService = cityService;
            _logger = logger;
        }

        [HttpGet]
        [Route("getAll")]
        public async Task<IActionResult> GetAll()
        {
            ResponseMessage obj = new ResponseMessage();

            var response = await _cityService.GetAll();
            if (response != null)
            {
                obj.StatusCode = ReturnStatus.Success;
            }
            else 
            {
                 obj.StatusCode = ReturnStatus.Failed;
            }
            obj.ResponseObj = response;
            return Ok(obj);
        }

   

        [HttpGet]
        [Route("getByID/{id}")]
        public async Task<IActionResult> GetByID(int id)
        {
            var response = await _cityService.GetByID(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post(RequestMessage rm)
        {
            var city = JsonConvert.DeserializeObject<City>(rm.RequestObj.ToString());
            var response = await _cityService.Add(city);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Put(RequestMessage rm)
        {
            var city = JsonConvert.DeserializeObject<City>(rm.RequestObj.ToString());
            var response = await _cityService.Update(city);
            return Ok(response);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _cityService.Delete(id);
            return Ok(response);
        }


    }
}
