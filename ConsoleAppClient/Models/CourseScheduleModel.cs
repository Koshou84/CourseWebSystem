namespace ConsoleAppClient.Models
{
    public class CourseScheduleModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public int Times { get; set; }
        public DateOnly Sdate { get; set; }
        public DateOnly Edate { get; set; }
        public string Location { get; set; } = string.Empty;
    }
}
