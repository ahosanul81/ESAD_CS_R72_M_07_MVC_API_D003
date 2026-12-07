using ESAD_CS_R72_M_07_MVC_API_D003.Models;
using ESAD_CS_R72_M_07_MVC_API_D003.Models.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Hosting;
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
        public IHttpActionResult PostDevice()
        {
            var inputData = HttpContext.Current.Request.Form["data"];

            if (String.IsNullOrEmpty(inputData))
            {
                return BadRequest("Device data is required.");
            }

            DeviceVM model;
            model = JsonConvert.DeserializeObject<DeviceVM>(inputData);
            Device device = new Device
            {
                DeviceName = model.DeviceName,
                ReleaseDate = model.ReleaseDate,
                Price = model.Price,
                Picture = model.Picture,
                OnSale = model.OnSale
            };

            if (ModelState.IsValid)
            {
                string image = UploadFile();


                if (image != null)
                {
                    device.Picture = image;
                }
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


            return BadRequest();
        }

        [HttpPost]
        [Route("File/Upload")]
        public string UploadFile()
        {
            var file = HttpContext.Current.Request.Files.Count > 0 ? HttpContext.Current.Request.Files[0] : null;

            if (file != null)
            {
                string ext = Path.GetExtension(file.FileName);
                string filePath = "~/Images/" + Path.GetFileName(file.FileName) + Path.GetRandomFileName() + ext;
                file.SaveAs(HostingEnvironment.MapPath(filePath));
                return filePath;
            }
            return "Something Went wrong";
        }


        [HttpPut]
        [Route("api/Devices/{id:int}")]
        public IHttpActionResult PutDevice(int id, DeviceVM model)
        {
            if (ModelState.IsValid)
            {

                var existingDevice = db.Devices.Include(x => x.Specs).FirstOrDefault(x => x.DeviceId == id);
                existingDevice.DeviceName = model.DeviceName;
                existingDevice.DeviceId = id;
                existingDevice.ReleaseDate = model.ReleaseDate;
                existingDevice.Price = model.Price;
                db.Specs.RemoveRange(existingDevice.Specs);
                foreach (var item in model.Specs)
                {
                    existingDevice.Specs.Add(new Spec
                    {
                        SpecName = item.SpecName,
                        Value = item.Value
                    });
                }
                db.SaveChanges();
                return Ok(existingDevice);
            }
            return BadRequest();
        }
    }
}
