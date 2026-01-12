using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.PasswordHasher
{
    public interface IHashPasswordInterface
    {
        public string Generate(string password);
        public bool Verify(string password,string hashpasswordFromBase);
    }
}
