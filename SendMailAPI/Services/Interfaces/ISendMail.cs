using SendMailAPI.Models.DOTs;

namespace SendMailAPI.Services.Interfaces
{
    public interface ISendMail
    {
        void SendMail(SendMailDTO sendMailDTO);
        Task<Object> SaveEmail(SendMailDTO sendMailDTO);
    }
}
