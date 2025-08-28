namespace MyFirstBlog
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }

        public int TweetId { get; set; }
        public Twitter Tweet { get; set; }
    }


}