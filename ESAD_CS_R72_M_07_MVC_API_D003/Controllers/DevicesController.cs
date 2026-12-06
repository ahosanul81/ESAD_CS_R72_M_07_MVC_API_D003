using ESAD_CS_R72_M_07_MVC_API_D003.Models;
using ESAD_CS_R72_M_07_MVC_API_D003.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
namespace ESAD_CS_R72_M_07_MVC_API_D003.Controllers
{
    public class DevicesController : ApiController
    {
        private DeviceDbContext db = new DeviceDbContext();


        // Get : api/Devices
        [HttpGet]
        [Route("api/Devices/GetDevices")]
        public IQueryable<Device> GetDevices()
        {
            return db.Devices.Include(x => x.Specs).AsQueryable();
        }
        [HttpGet]
        [Route("api/Devices/GetDevicess")]
        public IQueryable<Device> GetDevicess()
        {
            return db.Devices.Include(x => x.Specs).AsQueryable();
        }


        // Get : api/Devices/:id

        [HttpGet]
        [Route("api/Devices/{id:int}")]
        public IHttpActionResult Getdevice(int id )
        {
            var d = db.Devices.Include(x => x.Specs).FirstOrDefault(x => x.DeviceId == id);
            if (d != null)
            {
                return Ok(d);
            }
            return NotFound();
        }




        [HttpPost]
        [Route("api/Devices")]
        public IHttpActionResult PostDevice(DeviceVM model)
        {
            if (ModelState.IsValid)
            {
                Device device = new Device
                {
                    DeviceName = model.DeviceName,
                    ReleaseDate = model.ReleaseDate,
                    Price = model.Price,
                    Picture = model.Picture,
                    OnSale = model.OnSale
                };

                model.Specs.ForEach(s =>
                {
                    device.Specs.Add(new Spec
                    {
                        SpecName = s.SpecName,
                        Value = s.Value
                    });
                });
                db.Devices.Add(device);
                db.SaveChanges();
                return Ok(device);
            }
            return BadRequest("Data invalid!!!");
        }
    }
}
