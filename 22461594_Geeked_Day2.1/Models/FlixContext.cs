using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace _22461594_Geeked_Day2._1.Models
{
	public class FlixContext : DbContext
	{
        public FlixContext() : base("FlixDB")
        {
        }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Package> Packages { get; set; }
    }
}
