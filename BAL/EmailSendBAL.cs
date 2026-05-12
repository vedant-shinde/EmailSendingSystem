using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL
{
    public class EmailSendBAL
    {
        EmailSendDAL esd = new EmailSendDAL();

        public List<EmailSendModel> EmailNames()
        {
            return esd.EmailNames();
        }

        public string GetEmailById(int id)
        {
            return esd.GetEmailById(id);
        }
    }
}
