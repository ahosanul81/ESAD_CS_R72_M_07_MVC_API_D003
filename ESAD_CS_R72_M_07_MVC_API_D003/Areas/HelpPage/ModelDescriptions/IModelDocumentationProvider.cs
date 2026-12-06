using System;
using System.Reflection;

namespace ESAD_CS_R72_M_07_MVC_API_D003.Areas.HelpPage.ModelDescriptions
{
    public interface IModelDocumentationProvider
    {
        string GetDocumentation(MemberInfo member);

        string GetDocumentation(Type type);
    }
}