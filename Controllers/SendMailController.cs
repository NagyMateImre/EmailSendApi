using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendEmailApi.Models;
using SendEmailApi.Models.DTOs;
using SendEmailApi.Services.Interfaces;

namespace SendEmailApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        private readonly SendmailContext _context;

        public SendMailController(ISend send, SendmailContext context)
        {
            _context = context;
            this.send = send;
        }

        [HttpPost]
        public async Task<IActionResult> SendMail([FromBody] SendMailDTO sendMailDTO)
        {
            if (sendMailDTO == null)
            {
                return BadRequest(new { message = "Érvénytelen vagy üres kérés." });
            }

            try
            {
                send.SendMail(sendMailDTO);

                var mail = new Email
                {
                    Id = Guid.NewGuid(),
                    ToMail = sendMailDTO.To,
                    Subject = sendMailDTO.Subject,
                    Body = sendMailDTO.Body,
                    RegTime = DateTime.Now
                };

                await _context.AddAsync(mail);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Sikeres küldés" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new
                {
                    message = "Sikertelen mentés",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
