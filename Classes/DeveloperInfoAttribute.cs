using System;
namespace DZ11
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string Developer { get; set; }
        public string Date { get; set; }
        public DeveloperInfoAttribute(string developer)
        {
            Developer = developer;
            Date = "Не указана";
        }
        public DeveloperInfoAttribute(string developer, string date)
        {
            Developer = developer;
            Date = date;
        }
    }
}
