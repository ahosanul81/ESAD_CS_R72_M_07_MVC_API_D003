using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_07_MVC_API_D003.Models
{
    public class DeviceDbContext:DbContext
    {
        public DbSet<Device> Devices { get; set; }
        public DbSet<Spec> Specs { get; set; }
    }
}