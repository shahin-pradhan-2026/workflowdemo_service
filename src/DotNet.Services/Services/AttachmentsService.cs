using DotNet.ApplicationCore.DTOs;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.Services.Repositories.Interfaces;
using DotNet.Services.Services.Interfaces.Common;
using DotNet.Services.Repositories.Common;
using DotNet.Infrastructure.Persistence.Contexts;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.Services.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Repositories.Interfaces.Common.AdministrativeUnit;
using DotNet.Services.Repositories.Common.AdministrativeUnit;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;

namespace DotNet.Services.Services
{
    //GenericRepository<Users>,
    public class AttachmentsService : IAttachmentsService
    {
        private readonly IAttachmentsRepository _AttachmentsRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMouzaRepository _mouzaRepository;
        private readonly IThanaRepository _thanaRepository;


        ResponseMessage rm = new ResponseMessage();
        public AttachmentsService(
            IAttachmentsRepository AttachmentsRepository,
            IUserRepository userRepository,
            IMouzaRepository mouzaRepository,
            IThanaRepository thanaRepository

            )// : base(dotnetContext)
        {
            _AttachmentsRepository = AttachmentsRepository;
            _thanaRepository = thanaRepository;
            _userRepository = userRepository;
            _mouzaRepository = mouzaRepository;
            _thanaRepository = thanaRepository;
        }


        public async Task<ResponseMessage> GetAttachmentListByFileID(int id)
        {
            var response = await _AttachmentsRepository.GetAttachmentListByFileID(id);
            return response;
        }

        public async Task<ResponseMessage> SaveApplicationFileAttachments(IFormCollection formData)
        {
            var applicationFileMasterID = Convert.ToInt32(formData["applicationFileMasterID"]);
            int attachmentType = 1;
            int complainID = 0;
            int complainerID = 0;
            complainID = Convert.ToInt32(formData["ComplainID"]);
            complainerID = Convert.ToInt32(formData["ComplainerID"]);
            string attachmentName = "";
            if (Enum.TryParse(formData["attachmentTypeID"], out AttachmentTypeEnum attachmentTypeParsed))
            {
                attachmentType = Convert.ToInt32(attachmentTypeParsed);
                if (attachmentType == 1)
                {
                    attachmentName = "Audio";
                }else if (attachmentType == 2) { attachmentName = "Image"; }
                else if (attachmentType == 3) { attachmentName = "Video"; }
                else if (attachmentType == 3) { attachmentName = "Map"; }
                else  { attachmentName = "File"; }
            }

            if (!int.TryParse(formData["inspectionFileType"], out int inspectionFileType))
            {
                inspectionFileType = 1;
            }

            var response = await _AttachmentsRepository.SaveApplicationFileAttachments(formData, complainID, attachmentType, attachmentName,inspectionFileType);
            return response;
        }
    }
}
