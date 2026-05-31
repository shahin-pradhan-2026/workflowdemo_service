using DotNet.ApplicationCore.DTOs;
using DotNet.ApplicationCore.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Configuration;

using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;


namespace DotNet.ApplicationCore.Utils.Helper
{
    //public class SMSManager
    //{
    //    public DotNetContext _context;
    //    private readonly Payload _token;

    //    public SMSManager(
    //        AppDBContext context,
    //        Payload token
    //    )
    //    {
    //        _context = context;
    //        _token = token;
    //    }

    //    public bool SendSMS(int userId, string recipientMobileNo, string messageBody, NotificationArea notificationArea, string otp)
    //    {
    //        var notification = new SMSNotification
    //        {
    //            UserID = userId,
    //            RecipientMobileNo = recipientMobileNo,
    //            NotificationAreaID = notificationArea.NotificationAreaID,
    //            OTP = otp,
    //            ExpireDateTime = DateTime.Now.AddMinutes(notificationArea.ExpireTime),
    //            MessageBody = messageBody
    //        };

    //        bool result = false;

    //        try
    //        {
    //            _context.SMSNotifications.Add(notification);
    //            _context.SaveChanges();
    //            result = true;

    //            try
    //            {
    //                var response = SendSMSToServer(notification);

    //               // notification.SendingStatus = response.StatusCode == (int)//StatusCode.Success;
    //                notification.ReponseMessage = response.Message;

    //                _context.SMSNotifications.Update(notification);
    //                _context.SaveChanges();
    //            }
    //            catch (Exception ex)
    //            {
    //                notification.SendingStatus = false;
    //                notification.ReponseMessage = ex.Message;

    //                _context.SMSNotifications.Update(notification);
    //                _context.SaveChanges();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            // Log exception properly
    //            Console.WriteLine($"Error saving SMS notification: {ex.Message}");
    //        }

    //        return result;
    //    }

    //    private ResponseMessage SendSMSToServer(SMSNotification notification)
    //    {
    //        var response = new ResponseMessage();

    //        try
    //        {
    //            string baseUrl = ConfigurationManager.AppSettings["SMSBaseUrl"];
    //            string smsGatewayID = ConfigurationManager.AppSettings["SMSGatewayID"];
    //            string smsGatewayPassword = ConfigurationManager.AppSettings["SMSGatewayPassword"];
    //            string smsGatewayMasking = ConfigurationManager.AppSettings["SMSGatewayMasking"];

    //            using (var client = new HttpClient())
    //            {
    //                client.BaseAddress = new Uri(baseUrl);
    //                client.DefaultRequestHeaders.ExpectContinue = false;
    //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

    //                var content = new FormUrlEncodedContent(new[]
    //                {
    //                new KeyValuePair<string, string>("USER_CODE", smsGatewayID),
    //                new KeyValuePair<string, string>("User_Pass", smsGatewayPassword),
    //                new KeyValuePair<string, string>("MOBILE_NUMBER", notification.RecipientMobileNo),
    //                new KeyValuePair<string, string>("DTL_SMS", notification.MessageBody),
    //                new KeyValuePair<string, string>("MASKING", smsGatewayMasking)
    //            });

    //                var responseData = client.PostAsync("/api/SMS/PostSMSData", content).Result;

    //                if (!responseData.IsSuccessStatusCode)
    //                {
    //                   // response.StatusCode = (int)StatusCode.Failed;
    //                    response.Message = "Message send failed";
    //                }
    //                else
    //                {
    //                   // response.StatusCode = (int)StatusCode.Success;
    //                    response.Message = "Successfully sent";
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            response.Message = ex.Message;
    //            //response.StatusCode = (int)StatusCode.Failed;
    //        }

    //        return response;
    //    }
    //}

}