using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_07_MVC_API_D003.Models
{
    public class Spec
    {
        public int SpecId { get; set; }
        [Required, StringLength(50)]
        public string SpecName { get; set; }
        [Required, StringLength(50)]
        public string Value { get; set; }
        [Required,ForeignKey("Device")]
        public int DeviceId { get; set; }
        //nev
        public Device Device { get; set; }
    }
}