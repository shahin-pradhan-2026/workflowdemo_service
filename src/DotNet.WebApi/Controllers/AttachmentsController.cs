using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.DTOs.VM.AdministrativeUnit;
using DotNet.ApplicationCore.Entities;
using DotNet.Services.Services;
using DotNet.Services.Services.Common;
using DotNet.Services.Services.Common.AdministrativeUnit;
using DotNet.Services.Services.Interfaces;
using DotNet.Services.Services.Interfaces.Common;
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

namespace DotNet.WebApi.Controllers.Common
{
    [AllowAnonymous]
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentsController : ControllerBase
    {
        private readonly IAttachmentsService _attachmentsService;
        private readonly ILogger<AttachmentsController> _logger;

        public AttachmentsController(IAttachmentsService districtService, ILogger<AttachmentsController> logger)
        {
            _attachmentsService = districtService;
            _logger = logger;
        }

        //[HttpGet]
        //[Route("getAttachmentListByFileID/{id}")]
        //public async Task<IActionResult> GetAttachmentListByFileID(int id)
        //{
        //    var response = await _attachmentsService.GetAttachmentListByFileID(id);
        //    return Ok(response);
        //}


        [HttpGet]
        [Route("getAttachmentListByFileID/{id}")]
        public async Task<IActionResult> GetAttachmentListByFileID(int id)
        {
            var response = await _attachmentsService.GetAttachmentListByFileID(id);
            return Ok(response);
        }

        [HttpGet]
        [Route("getAttachmentListByComplainID/{id}")]
        public async Task<IActionResult> GetAttachmentListByComplainID(int id)
        {
            var response = await _attachmentsService.GetAttachmentListByFileID(id);
            return Ok(response);
        }
        [HttpPost]
        [Route("excelUpload")]
        public async Task<IActionResult> ExcelUpload(RequestMessage requestMessage)
        {
            VMAttachments attachment = JsonConvert.DeserializeObject<VMAttachments>(requestMessage.RequestObj.ToString());
            //var response = await _attachmentsService.ExcelUpload(attachment);
            return Ok(null);
        }

        //[HttpPost]
        //[Route("saveAttachmentWithDataMigrationRawDataID_Mobile")]
        //[ResponseType(typeof(ResponseMessage))]
        //public ResponseMessage SaveAttachmentWithDataMigrationRawDataID_Mobile()
        //{
        //    var data = new _attachmentsService.SaveAttachmentWithDataMigrationRawDataID_Mobile();
        //    return data;
        //}
        [HttpPost]
        [Route("saveApplicationFileAttachments")]
        public async Task<IActionResult> SaveApplicationFileAttachments(IFormCollection formData)
        {
            var response = await _attachmentsService.SaveApplicationFileAttachments(formData);
            return Ok(response);
        }
    }
}
