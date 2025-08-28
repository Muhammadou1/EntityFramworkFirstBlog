namespace MyFirstBlog
{
    public class Twitter
    {
        public int Id { get; set; }
        public string Url { get; set; }

        public List<Comment> TwitterComments { get; set; } = new();

    }


}