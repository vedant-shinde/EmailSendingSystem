using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace EmailSendTask.Controllers
{
    public class EmailSendCtrlController : Controller
    {
        EmailSendBAL esb = new EmailSendBAL();
        // GET: EmailSendCtrl
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult EmailNames()
        {
            return Json(esb.EmailNames(), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEmailById(int id)
        {
            return Json(esb.GetEmailById(id), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateInput(false)]
        public JsonResult SendEmail(int id, string subject, string body)
        {
            string em = esb.GetEmailById(id);
            string myemail = "vedantshinde3471@gmail.com";
            string mypass = "eewh mlqr dnqv qzjh";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(myemail);
            mail.To.Add(em);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(myemail, mypass);
            smtp.EnableSsl = true;
            smtp.Send(mail);

            return Json("Mail Send Successfully : " + em);
        }
    }
}