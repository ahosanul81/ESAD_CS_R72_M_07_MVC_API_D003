using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ESAD_CS_R72_M_07_MVC_API_D003.Models.ViewModels
{
    public class SpecVM
    {
        public string SpecName { get; set; }
        [Required, StringLength(50)]
        public string Value { get; set; }
    }
}