using System;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniSocialWeb.Data;

namespace MiniSocialWeb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlServer(
                Configuration.ConnectionString
            );

            // Pass the options to the context
            using var context = new AppDbContext(optionsBuilder.Options);

            Configuration.Seed(context);

            while (true)
            {
                GetAllTheUsersAndCount(context);
                GetMessagesByUser(context);
                Console.WriteLine(ShowMessages(context));
                CreateMessage(context);
            }
        }

        public static string ShowMessages(AppDbContext context)
        {
            var messages = context.Messages.Select(x => new {x.Sender, x.Content});

            StringBuilder sb = new StringBuilder();

            foreach(var item in messages)
            {
                sb.AppendLine($"{item.Sender.Username}: {item.Content}");
            }

            return sb.ToString().Trim();
        }

        public static void CreateMessage(AppDbContext context)
        {
            Console.WriteLine("Write a message here:");
            var message = Console.ReadLine();

            var You = new User()
            {
                Username = "You",
                Email = "you@example.bg"
            };

            context.Users.Add(You);

            var myMessage = new Message()
            {
                Content = message,
                Sender = You,
                SenderId = You.Id
            };

            context.Messages.Add(myMessage);

            context.SaveChanges();

        }

        public static void GetAllTheUsersAndCount(AppDbContext context)
        {
            var usersWithMessageCount = context.Users
            .Select(u => new
            {
                u.Id,
                u.Username,
                MessageCount = u.Messages.Count
            }).ToList();

            foreach (var user in usersWithMessageCount)
            {
                Console.WriteLine($"{user.Username} sent {user.MessageCount} messages");
            }


        }


        public static void GetMessagesByUser(AppDbContext context)
        {
            int userId = 1;

            var userMessages = context.Messages
                .Where(m => m.SenderId == userId)
                .Select(m => new
                {
                    m.Id,
                    m.Content,
                    SenderName = m.Sender.Username
                })
                .ToList();

            foreach (var msg in userMessages)
            {
                Console.WriteLine($"Message {msg.Id} from {msg.SenderName}: {msg.Content}");
            }


        }
    }
}
