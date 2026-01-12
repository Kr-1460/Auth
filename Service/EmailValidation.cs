using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;

namespace Service
{
    public class EmailValidation
    {
        public static bool isValid(string useremail)
        {
            try
            {
                var email = new MailAddress(useremail);
                return email.Address == useremail;
            }
            catch (Exception)
            {

                return false;
            }
        }
    }
}
