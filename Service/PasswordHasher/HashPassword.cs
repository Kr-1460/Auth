using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;


namespace Service.PasswordHasher
{
    public class HashPassword : IHashPasswordInterface
    {
        public string Generate(string password)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(password);
        }

        public bool Verify(string password, string hashpasswordFromBase)
        {
           return BCrypt.Net.BCrypt.EnhancedVerify(password, hashpasswordFromBase);
        }
    }
}
