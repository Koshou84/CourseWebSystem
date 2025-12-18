namespace ConsoleAppClient.Models
{
    public class ShopOrderModel
    {
        public Guid Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public DateOnly CourseStartDate { get; set; }
        public DateOnly CourseEndDate { get; set; }
        public int Times { get; set; }
    }
}
