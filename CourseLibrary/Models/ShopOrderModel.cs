using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseLibrary.Models
{
    public class ShopOrderModel
    {
        public Guid Id { get; set; }
        public string CourseName { get; set; }
        public string TeacherName { get; set; }
        public DateOnly CourseStartDate { get; set; }
        public DateOnly CourseEndDate { get; set; }
        public int Times { get; set; }
    }

   
}
