namespace WebApiLearn.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Price { get; set; }

    }

    //public class Book
    //{
    //    public int Id { get; set; }
    //    public string Title { get; set; }
    //    public List<string> Author { get; set; }
    //    public int Price { get; set; }

    //    public Publisher Publisher { get; set; }
    //}

    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }

}
