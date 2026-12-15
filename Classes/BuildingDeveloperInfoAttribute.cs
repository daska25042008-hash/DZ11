using System;
namespace DZ11
{
    [AttributeUsage(AttributeTargets.Class)]
    public class BuildingDeveloperInfoAttribute : Attribute
    {
        public string Developer { get; set; }
        public string Organization { get; set; }
        public BuildingDeveloperInfoAttribute(string developer, string organization)
        {
            Developer = developer;
            Organization = organization;
        }
    }
}
