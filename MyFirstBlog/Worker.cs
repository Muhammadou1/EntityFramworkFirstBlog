
using Microsoft.EntityFrameworkCore;
using System;
using static Azure.Core.HttpHeader;


namespace MyFirstBlog
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly BloggingContext _context;

        public Worker(ILogger<Worker> logger, BloggingContext context)
        {
            _logger = logger;
            _context = context;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            List<Twitter> loadTweet = await _context.Tweets.ToListAsync();
            List<Comment> loadComment = await _context.TwitterComments.ToListAsync();

            Twitter[] tweets = {
                new() {Url = "twitter.com/1", TwitterComments = [new Comment() { Content = "I'm Happy"},
                     new Comment() { Content = "I'm Sad"}]},
                new() {Url = "twitter.com/2", TwitterComments = [new Comment() { Content = "I'm Eating"},
                     new Comment() { Content = "I'm Sleeping"}]},

                new() {Url = "twitter.vom/3", TwitterComments = [new Comment() { Content = "I'm at the gym" }]},

            };

            
            await _context.Tweets.AddRangeAsync(tweets);

            await _context.SaveChangesAsync();





        }
    }
}
 