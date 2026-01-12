using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class DBContextFactory : IDesignTimeDbContextFactory<UserDbContext>
    {
        public UserDbContext CreateDbContext(string[] args)
        {
            var optionbuilder = new DbContextOptionsBuilder<UserDbContext>();
            optionbuilder.UseNpgsql("Host=dbuser;Port=5432;Database=service;Username=postgres;Password=1234");
            return new UserDbContext(optionbuilder.Options);
        }
    }
}
