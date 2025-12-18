using System.ComponentModel.DataAnnotations;

namespace CourseWebApp.ViewModels
{
    public class UserChgInfoViewModel
    {
        [Required]
        public string Name { get; set; }
        public string Mobile { get; set; }
    }
}
