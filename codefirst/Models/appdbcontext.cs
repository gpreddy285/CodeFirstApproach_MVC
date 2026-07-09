using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace codefirst.Models
{
    public class appdbcontext:DbContext
    {
        public appdbcontext():base("name=appdbcontext")
        {
        }
        public DbSet<User> users { get; set; }
    }
}