using DotNet.ApplicationCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DotNet.Services.Repositories.Infrastructure;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;

namespace DotNet.Services.Repositories.Interfaces
{

    public interface IAttachmentsRepository //: ICommonRepository<Attachments>
    {
        Task<ResponseMessage> GetAttachmentListByFileID(int id);
        Task<ResponseMessage> SaveApplicationFileAttachments(IFormCollection formData, int applicationFileMasterID, int attachmentType ,string attachmentName, int inspectionFileType);
    }
}
