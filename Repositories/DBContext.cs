using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class UserDbContext :DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext>options):base(options) { }
        public DbSet<UserEntity> users { get; set; }
    }
}
