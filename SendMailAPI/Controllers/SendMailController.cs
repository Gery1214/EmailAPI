using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailAPI.Models.DOTs;
using SendMailAPI.Services.Interfaces;

namespace SendMailAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISendMail send;

        public SendMailController(ISendMail send)
        {
            this.send = send;
        }

        [HttpPost]
        public void SendMail(SendMailDTO sendMailDTO)
        { 
            send.SendMail(sendMailDTO);

            return StatusCode(201, new { message = "Sikeres küldés"});
        }
    }
}
