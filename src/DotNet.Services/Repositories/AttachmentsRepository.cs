using DotNet.ApplicationCore.DTOs;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.Utils.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DotNet.Infrastructure.Persistence.Contexts;
using AutoMapper;
using Microsoft.Extensions.Logging;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.Services.Repositories.Interfaces;
using DotNet.ApplicationCore.Utils.Enums;
using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using System.Net.Mail;
using OfficeOpenXml;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using System.Globalization;
using Microsoft.AspNetCore.Http.Internal;
using System.Drawing;
using DotNet.ApplicationCore.DTOs.VM;
using Microsoft.Extensions.Configuration;
using DotNet.ApplicationCore.DTOs.Common;
using System.Xml.Linq;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using DotNet.Services.Repositories.Interfaces.Common.AdministrativeUnit;
using DotNet.Services.Repositories.Common.AdministrativeUnit;
using DotNet.ApplicationCore.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using DotNet.Infrastructure.Persistence;
using System.Data.SqlClient;
using System.Data.Entity;
using System.ComponentModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;

namespace DotNet.Services.Repositories
{
    public class AttachmentsRepository : IAttachmentsRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;


        public AttachmentsRepository(
            DotNetContext context,
            IHttpContextAccessor httpContextAccessor,
            IMapper mapper,
            IConfiguration configuration
            )
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _configuration = configuration;
        }
        public async Task<ResponseMessage> GetAttachmentListByFileID(int id)
        {
            ResponseMessage responseMessage = new ResponseMessage();
            var fileShowPath = _configuration.GetSection("FilePath:fileShowPath");
            string currentYear=DateTime.Now.Year.ToString();
            List<Attachments> lstAttachments = _context.Attachments.Where(x => x.ReferenceID == id).ToList();
            foreach (Attachments attachment in lstAttachments)
            {
               // attachment.AttachmentLink = fileShowPath.Value + "/" + attachment.AttachmentLink + "/" + attachment.AttachmentName;
                attachment.AttachmentLink = fileShowPath.Value + "/" + currentYear + "/" + attachment.FileContent;
            }
            responseMessage.ResponseObj = lstAttachments;
            responseMessage.StatusCode = ReturnStatus.Success;
            return await Task.FromResult(responseMessage);
        }
        //public ResponseMessage SaveAttachmentWithDataMigrationRawDataID_Mobile()
        //{
        //    ResponseMessage responseMessage = new ResponseMessage();

        //    var httpRequest = System.Web.HttpContext.Current.Request;
        //    int dataMigrationID = Convert.ToInt32(httpRequest.Form["dataMigrationID"]);
        //    int attachmentTypeID = Convert.ToInt32(httpRequest.Form["attachmentTypeID"]);
        //    string licenseNumber = httpRequest.Form["licenseNumber"];
        //    int userAutoID = Convert.ToInt32(httpRequest.Form["userAutoID"]);

        //    string fileSavePath = System.Configuration.ConfigurationManager.AppSettings["ImageSavePath"];
        //    string fileGetPath = System.Configuration.ConfigurationManager.AppSettings["ImageViewURL"];

        //    var reader = new StreamReader(httpRequest.InputStream);
        //    string[] keys = httpRequest.Form.AllKeys;
        //    var file = httpRequest.Files[0];
        //    var filePath = string.Empty;

        //        try
        //        {


        //            if (file != null)
        //            {
        //                #region file Save into drive
        //                string fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
        //                filePath = Path.Combine(fileSavePath, fileName.ToString());
        //                file.SaveAs(filePath);
        //                #endregion


        //                //oAttachment.ReferenceType = dataMigration.ProfileTypeID.Value;
        //                //oAttachment.ReferenceID = 0;
        //                //oAttachment.DataMigrationRawDataID = Convert.ToInt32(dataMigrationID);
        //                //oAttachment.FileFormat = Path.GetExtension(file.FileName);
        //                //oAttachment.AttachementTypeID = Convert.ToInt32(attachmentTypeID);
        //                //if (!string.IsNullOrEmpty(licenseNumber))
        //                //{
        //                //    oAttachment.LicenseNumber = licenseNumber;
        //                //}
        //                //oAttachment.AttachmentName = attachmentType.AttachmentType;
        //                //oAttachment.FileContent = fileName;
        //                //oAttachment.Notes = null;
        //                //oAttachment.Status = 0;
        //                //oAttachment.CreatedBy = userAutoID.ToString();
        //                //oAttachment.CreatedDate = DateTime.Now;
        //                //oAttachment.UpdatedBy = userAutoID.ToString();
        //                //oAttachment.UpdatedDate = DateTime.Now;
        //                //dbContext.Attachments.Add(oAttachment);
        //                //#endregion
        //            }
        //            //dbContext.SaveChanges();
        //            //var attachmentList = dbContext.Attachments.Where(x => x.DataMigrationRawDataID == dataMigrationID).ToList();
        //            //responseMessage.StatusCode = (int)ReturnStatus.Success;
        //            //oAttachment.AttachmentLink = fileGetPath + oAttachment.FileContent;
        //            //responseMessage.ResponseObj = oAttachment;
        //        }
        //        catch (Exception ex)
        //        {
        //            responseMessage.StatusCode = (ReturnStatus)(int)ReturnStatus.Failed;
        //            responseMessage.Message = ex.Message;
        //        }

        //    return responseMessage;
        //}

        public async Task<ResponseMessage> SaveApplicationFileAttachments(IFormCollection formData, int applicationFileMasterID, int attachmentType,string attachmentTypeName, int inspectionFileType)
        {
            ResponseMessage responseMessage = new();

            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            var fileGetPath = _configuration.GetSection("FilePath:fileGetPath");

            _context.Database.BeginTransaction();

            try
            {
                var files = formData.Files;

                var fileMaster = _context.Attachments.SingleOrDefault(x => x.AttachmentID == applicationFileMasterID);
                //if (fileMaster == null)
                //{
                //    throw new Exception("There is no master file");
                //}

                foreach (var file in files)
                {

                    //// string sFileSavePath = fileGetPath.Value?.ToString() + "\\" + fileMaster.CreatedDate.Year.ToString();

                    //string fileName = DateTime.Now.Year.ToString() + "_" + DateTime.Now.ToString("ddMMyyyyHHmmssfff") + "_" + file.FileName + "_" + applicationFileMasterID.ToString().PadLeft(10, '0').ToString() + "." + file.FileName.Split(".")[1];

                    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                    string fileName = $"{DateTime.Now.Year}_{DateTime.Now:ddMMyyyyHHmmssfff}_{fileNameWithoutExtension}_{applicationFileMasterID.ToString().PadLeft(10, '0')}.{file.FileName.Split(".")[1]}";


                    string sFileSavePath = fileGetPath.Value?.ToString();
                    string yearFolder = DateTime.Now.Year.ToString();

                    string yearFolderPath = Path.Combine(sFileSavePath, yearFolder);

                    if (!Directory.Exists(yearFolderPath))
                    {
                        Directory.CreateDirectory(yearFolderPath);
                    }

                    // Combine the year folder path with the file name
                    var filePath = Path.Combine(yearFolderPath, fileName);

                    // Now 'filePath' contains the complete path including the file name in the year-specific folder



                    using (FileStream fs = File.Create(filePath))
                    {
                        file.CopyTo(fs);
                    }

                    Attachments oAttachment = new();
                    oAttachment.ReferenceType = inspectionFileType;
                    oAttachment.ReferenceID = applicationFileMasterID;
                    oAttachment.FileFormat = Path.GetExtension(file.FileName);
                    oAttachment.AttachementTypeID = attachmentType;
                    oAttachment.AttachmentName = attachmentTypeName;
                   // oAttachment.AttachmentLink = fileMaster.CreatedDate.Year.ToString();
                    oAttachment.FileContent = fileName;
                    oAttachment.Notes = null;
                    oAttachment.Status = 1;
                    oAttachment.CreatedBy = userId;
                    oAttachment.CreatedDate = DateTime.Now;
                    oAttachment.UpdatedBy = userId;
                    oAttachment.UpdatedDate = DateTime.Now;

                    _context.Attachments.Add(oAttachment);
                }

                _context.SaveChanges();
                _context.Database.CurrentTransaction?.Commit();

                var attachmentList = _context.Attachments.Where(x => x.ReferenceID == applicationFileMasterID).ToList();
                responseMessage.StatusCode = ReturnStatus.Success;
                responseMessage.ResponseObj = attachmentList;
            }
            catch (Exception ex)
            {
                _context.Database.CurrentTransaction?.Rollback();

                responseMessage.Message = ex.Message;
                responseMessage.StatusCode = ReturnStatus.Failed;
            }

            return responseMessage;
        }
    }
}

