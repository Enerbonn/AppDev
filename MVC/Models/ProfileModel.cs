namespace MVC.Models
{
    public class ProfileModel
    {
        public string Name { get; set; }
        public string Course { get; set; }
        public string Hobby { get; set; }

        public ProfileModel(string name, string course, string hobby)
        {
            Name = name;
            Course = course;
            Hobby = hobby;
        }
    }
}
