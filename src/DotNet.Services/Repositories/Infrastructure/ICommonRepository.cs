
using DotNet.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DotNet.Services.Repositories.Infrastructure
{
    public interface ICommonRepository
    {
        Task<bool> SendSMS(Users user, string recipientMobileNo, string messageBody, NotificationArea notificationArea, string otp);
           
    }
}