using SendEmailApi.Models.DTOs;
using System.Security.Cryptography;

namespace SendEmailApi.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDTO sendMailDTO);
    }
}
