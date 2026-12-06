namespace ESAD_CS_R72_M_07_MVC_API_D003.Migrations
{
    using ESAD_CS_R72_M_07_MVC_API_D003.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<ESAD_CS_R72_M_07_MVC_API_D003.Models.DeviceDbContext>
    {

        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ESAD_CS_R72_M_07_MVC_API_D003.Models.DeviceDbContext db)
        {
            Device d = new Device()
            {
                DeviceName = "S27 Ultra",
                ReleaseDate = new DateTime(2026, 11, 10),
                OnSale = true,
                Price = 170000M,
            };
            d.Specs = new Spec[]
            {
                new Spec{SpecName= "RAM", Value= "12GB"},
                new Spec{SpecName= "Storage", Value= "256GB"},
            };
            db.Devices.Add(d);
            db.SaveChanges();
        }
    }
}
