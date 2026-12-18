
using System;

namespace Program.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string OrganizationName { get; }

        public DeveloperInfoAttribute(
            string developerName,
            string organizationName)
        {
            DeveloperName = developerName;
            OrganizationName = organizationName;
        }
    }
}
