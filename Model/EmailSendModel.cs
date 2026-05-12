using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EmailSendModel
    {
        public int Id { get; set; }
        public string Sname { get; set; }
        public string EmailAdd { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
