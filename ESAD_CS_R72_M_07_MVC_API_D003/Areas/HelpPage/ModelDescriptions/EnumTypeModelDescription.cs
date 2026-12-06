using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ESAD_CS_R72_M_07_MVC_API_D003.Areas.HelpPage.ModelDescriptions
{
    public class EnumTypeModelDescription : ModelDescription
    {
        public EnumTypeModelDescription()
        {
            Values = new Collection<EnumValueDescription>();
        }

        public Collection<EnumValueDescription> Values { get; private set; }
    }
}