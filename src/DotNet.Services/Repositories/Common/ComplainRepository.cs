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
using DotNet.ApplicationCore.Entities;
using Microsoft.Extensions.Logging;
using DotNet.Services.Repositories.Interfaces.Common;
using DotNet.Services.Repositories.Infrastructure;
using DotNet.Services.Repositories.Interfaces;
using DotNet.ApplicationCore.Utils.Enums;
using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.DTOs.Common;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using DotNet.ApplicationCore.DTOs.VM;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
using Xunit;
using Microsoft.Extensions.Configuration;


namespace DotNet.Services.Repositories.Common 
{
    public class ComplainRepository : IComplainRepository
    {
        public DotNetContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
  
        public ComplainRepository(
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

        public async Task<List<VMComplainList>> GetAllComplainList()
        {
            try
            {
                // Load all complains
                var complains = await _context.Complains
                    .AsNoTracking()
                    .ToListAsync();

                // Load all users (for AgentID → UserAutoID mapping)
                var users = await _context.Users
                    .AsNoTracking()
                    .ToListAsync();

                // Load all application statuses
                var statuses = await _context.ApplicationStatuss
                    .AsNoTracking()
                    .ToListAsync();

                // Map complains to VMComplainList
                var result = complains.Select(c =>
                {
                    var requestUser = users.FirstOrDefault(u => u.UserAutoID == c.RequestorId);
                    var applicationStatus = statuses.FirstOrDefault(s => s.ApplicationStatusID == c.Status);

                    return new VMComplainList
                    {
                        ComplainID = c.ComplainID,
                        Title = c.Title,
                        EventName = c.EventName,
                        EventDate = c.EventDate,
                        RequestedAmount = c.RequestedAmount,
                        Purpose = c.Purpose,
                        RecordDate = c.RecordDate,
                        CreatedDate = c.CreatedDate,
                        Status = c.Status,
                        AgentID = c.AgentID,
                        UserFullName = requestUser?.UserFullName ?? string.Empty,
                        StatusName = applicationStatus?.ApplicationStatusName ?? string.Empty
                    };
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {

                throw;
            }
          
        }

        public async Task<VMComplain> Add(Complain complain)
        {
            int complainID = 0;
            VMComplain vMComplainList = new VMComplain();
            var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();
            _context.Complains.Add(complain);
            _context.SaveChanges();
            return await GetByID(complain.ComplainID);
        }
        public async Task<VMComplain> GetByID(int id)
        {
            try
            {
                var result = await _context.Complains
                    .Where(x => x.ComplainID == id)
                    .Select(x => new VMComplain
                    {
                        ComplainID = x.ComplainID,
                        Title = x.Title,
                        RequestorId = x.RequestorId, 
                        SponsorshipTypeId = x.SponsorshipTypeId,
                        EventName = x.EventName,
                        EventDate = x.EventDate,
                        RequestedAmount = x.RequestedAmount,
                        Purpose = x.Purpose,
                        RecordDate = x.RecordDate,
                        CreatedDate = x.CreatedDate,
                        Renarks = x.Renarks,
                        Status = x.Status,
                        CreatedBy = x.CreatedBy,
                        UpdatedBy = x.UpdatedBy,
                        UpdatedDate = x.UpdatedDate,
                        ApplicationStatusID = x.Status

                    })
                    .FirstOrDefaultAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving sponsorship request data", ex);
            }
        }



        public async Task<VMComplainList?> GetComplainListByID(int id)
        {
            try
            {
                // Load complain entity
                var complain = await _context.Complains
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.ComplainID == id);

                if (complain == null)
                    return null;

                // Load related user (agent/requestor)
                var loginUser = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserAutoID == complain.AgentID);

                // Load related status
                var applicationStatus = await _context.ApplicationStatuss
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ApplicationStatusID == complain.Status);

                // Map to VMComplainList safely
                var result = new VMComplainList
                {
                    ComplainID = complain.ComplainID,
                    RecordDate = complain.RecordDate,
                    ComplainCategoryID = complain.ComplainCategoryID,
                    AgentID = complain.AgentID,
                    BPNumber = complain.BPNumber,
                    ComplainDetails = complain.ComplainDetails,
                    CurrentPosition = complain.CurrentPosition,
                    MainUnitID = complain.MainUnitID,
                    PresentRank = complain.PresentRank,
                    IsActionable = complain.IsActionable,
                    IsAssigned = complain.IsAssigned,
                    CompleteDate = complain.CompleteDate,
                    Priority = complain.Priority,
                    ComplainNo = complain.ComplainNo,
                    Latitude = complain.Latitude,
                    Longitude = complain.Longitude,
                    CreatedDate = complain.CreatedDate,
                    Status = complain.Status,
                    CreatedBy = complain.CreatedBy,
                    UpdatedBy = complain.UpdatedBy,
                    UpdatedDate = complain.UpdatedDate,
                    UserFullName = loginUser?.UserFullName ?? string.Empty,
                    StatusName = applicationStatus?.ApplicationStatusName ?? string.Empty
                };

                return result;
            }
            catch (Exception ex)
            {
                // Log exception if you have a logger
                throw new Exception($"Error retrieving complain by ID {id}", ex);
            }
        }


        public async Task<VMComplain> SaveComplain(VMComplain vmComplain)
        {
            try
            {
                var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

                // Check if complain already exists by BPNumber
                var existing = await _context.Complains
                    .FirstOrDefaultAsync(x => x.BPNumber == vmComplain.BPNumber);

                if (existing != null)
                {
                    vmComplain.ComplainID = existing.ComplainID;
                    return await Update(vmComplain);
                }

                // ---------------------
                // Otherwise SAVE NEW
                // ---------------------
                var complainEntity = new Complain
                {
                    Title = vmComplain.Title,
                    RequestorId = vmComplain.AgentID, // Agent is Requestor
                    SponsorshipTypeId = vmComplain.SponsorshipTypeId,
                    EventName = vmComplain.EventName,
                    EventDate = vmComplain.EventDate,
                    RequestedAmount = vmComplain.RequestedAmount,
                    Purpose = vmComplain.Purpose,
                    RecordDate = vmComplain.RecordDate ?? DateTime.Now,
                    CreatedDate = DateTime.Now,
                    Renarks = vmComplain.Renarks,
                    Status = vmComplain.Status ?? 1,
                    CreatedBy = userId
                };

                _context.Complains.Add(complainEntity);
                await _context.SaveChangesAsync();

                //}

                //// Save Attachments if any
                //if (vmComplain.lstAttachment != null && vmComplain.lstAttachment.Any())
                //{
                //    await SaveAttachmentsAsync(vmComplain.lstAttachment, complainEntity.ComplainID, userId);
                //}

                return await GetByID(complainEntity.ComplainID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving sponsorship request data", ex);
            }
        }


        private int GenerateComplainNo()
        {
            try
            {
                string yearPrefix = DateTime.Now.Year.ToString().Substring(2, 2);
               // var lastComplain = _context.Complains.LastOrDefault();
                int nextSequence = 1;

                int? lastComplainNo = _context.Complains
                              .OrderByDescending(c => c.ComplainNo)
                              .Select(c => (int?)c.ComplainNo)
                              .FirstOrDefault();


                if (lastComplainNo != null)
                {
                    string lastYearPrefix = lastComplainNo.ToString().Substring(0, 2);
                    if (lastYearPrefix == yearPrefix)
                    {
                        string lastSeqStr = lastComplainNo.ToString().Substring(2, 5);
                        int lastSeq = int.Parse(lastSeqStr);
                        nextSequence = lastSeq + 1;
                    }
                    else
                    {
                        nextSequence = 1;
                    }
                }
                string sequencePart = nextSequence.ToString("D5");
                string complainNoStr = yearPrefix + sequencePart;
                return int.Parse(complainNoStr);
            }
            catch (Exception ex)
            {

                throw;
            }
       
        }


        private async Task SaveAttachmentsAsync(List<Attachments> attachments, int complainId, int userId)
        {
            if (attachments == null || !attachments.Any())
                return;

            // Correct way to read nested config
            var fileGetPath = _configuration["FilePath:fileGetPath"];
            if (string.IsNullOrEmpty(fileGetPath))
                throw new Exception("FilePath:fileGetPath is missing in appsettings.json");

            foreach (var attachment in attachments)
            {
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(attachment.AttachmentName);
                string extension = Path.GetExtension(attachment.AttachmentName);
                string fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}_{fileNameWithoutExtension}_{complainId:D10}{extension}";

                string yearFolder = DateTime.Now.Year.ToString();
                string yearFolderPath = Path.Combine(fileGetPath, yearFolder);

                if (!Directory.Exists(yearFolderPath))
                    Directory.CreateDirectory(yearFolderPath);

                var filePath = Path.Combine(yearFolderPath, fileName);

                if (!string.IsNullOrEmpty(attachment.FileContent))
                {
                    byte[] fileBytes = Convert.FromBase64String(attachment.FileContent);
                    await File.WriteAllBytesAsync(filePath, fileBytes);
                }

                var oAttachment = new Attachments
                {
                    ReferenceType = 1,
                    ReferenceID = complainId,
                    AttachementTypeID = attachment.AttachementTypeID,
                    FileFormat = extension,
                    AttachmentName = attachment.AttachmentName,
                    AttachmentLink = filePath,
                    FileContent = fileName,
                    Notes = attachment.Notes,
                    Status = 1,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    UpdatedBy = userId,
                    UpdatedDate = DateTime.Now
                };

                _context.Attachments.Add(oAttachment);
            }

            await _context.SaveChangesAsync();
        }



        public async Task<VMComplain> Update(VMComplain entity)
        {
        
            try
            {
                var userId = await _httpContextAccessor.HttpContext.User.GetUserAutoIdFromClaimIdentity();

                // Fetch the actual entity from DB
                var data = await _context.Complains
                    .FirstOrDefaultAsync(x => x.ComplainID == entity.ComplainID);

                if (data == null)
                    throw new Exception("Complain not found");

           

                data.RecordDate = entity.RecordDate ?? data.RecordDate;
                //data.ComplainCategoryID = entity.ComplainCategoryID;
               // data.BPNumber = entity.BPNumber;
               // data.ComplainDetails = entity.ComplainDetails;
               // data.MainUnitID = mainUnit?.MainUnitID ?? data.MainUnitID;
               // data.PresentRank = entity.PresentRank;
               // data.CurrentPosition = entity.CurrentPosition;
               // data.IsActionable = entity.IsActionable;
               // data.IsAssigned = entity.IsAssigned;
               // data.CompleteDate = entity.CompleteDate;
                //data.Priority = entity.Priority;

               // data.Latitude = entity.Latitude;
               // data.Longitude = entity.Longitude;
                data.Status = entity.Status ?? data.Status;
                data.UpdatedDate = DateTime.Now;
                data.UpdatedBy = userId;

                _context.Complains.Update(data);
                await _context.SaveChangesAsync();

           
               // await transaction.CommitAsync();

                return await GetByID(data.ComplainID);
            }
            catch (Exception ex)
            {
               // await transaction.RollbackAsync();
                throw new Exception("Error updating complain data", ex);
            }
        }

        public async Task<bool> Delete(int id)
        {
            var data = await GetByID(id);
            if (data != null)
            {
                _context.Entry(data).State = EntityState.Deleted;
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public async Task<VMComplainList> GetComplainListByFilter(VMComplain entity)
        {
            try
            {
                // Build query with filters
                var query = _context.Complains.AsNoTracking().AsQueryable();

                if (entity.ComplainID > 0)
                    query = query.Where(c => c.ComplainID == entity.ComplainID);

                if (!string.IsNullOrEmpty(entity.BPNumber))
                    query = query.Where(c => c.BPNumber == entity.BPNumber);

                if (entity.RecordDate.HasValue)
                    query = query.Where(c => c.RecordDate == entity.RecordDate.Value.Date);

                if (entity.AgentID.HasValue)
                    query = query.Where(c => c.AgentID == entity.AgentID);

                if (entity.CreatedDate.HasValue)
                    query = query.Where(c => c.CreatedDate == entity.CreatedDate.Value.Date);

                var complain = await query.FirstOrDefaultAsync();
                if (complain == null)
                    return null;

                // Load related data
                
                var agentUser = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.UserAutoID == complain.AgentID);

                // Map to VMComplainList
                var result = new VMComplainList
                {
                    ComplainID = complain.ComplainID,
                    RecordDate = complain.RecordDate,
                    ComplainCategoryID = complain.ComplainCategoryID,
                    AgentID = complain.AgentID,
                    BPNumber = complain.BPNumber,
                    ComplainDetails = complain.ComplainDetails,
                    CurrentPosition = complain.CurrentPosition,
                    MainUnitID = complain.MainUnitID,
                    PresentRank = complain.PresentRank,
                    IsActionable = complain.IsActionable,
                    IsAssigned = complain.IsAssigned,
                    CompleteDate = complain.CompleteDate,
                    Priority = complain.Priority,
                    ComplainNo = complain.ComplainNo,
                    Latitude = complain.Latitude,
                    Longitude = complain.Longitude,
                    CreatedDate = complain.CreatedDate,
                    Status = complain.Status,
                    CreatedBy = complain.CreatedBy,
                    UpdatedBy = complain.UpdatedBy,
                    UpdatedDate = complain.UpdatedDate,
                    UserFullName  = agentUser?.UserFullName,
                };

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}

