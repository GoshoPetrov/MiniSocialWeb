using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MiniSocialWeb.Data;

namespace MiniSocialWeb
{
    internal class Configuration
    {

        public static string ConnectionString = "Server=(localdb)\\mssqllocaldb;Database=HomeWork;Trusted_Connection=True;MultipleActiveResultSets=true";
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            //var users = context.Users.ToList();

            if (context.Users.Any())
            {
                // already seeded
                Console.WriteLine("Already seeded.");
                return;
            }

            Console.WriteLine("Creating seed data.");

            var Jerry = new User()
            {
                Username = "Jerry",
                Email = "Jerry@example.bg"
            };

            var Merry = new User()
            {
                Username = "Merry",
                Email = "Merry@example.bg"
            };

            context.Users.Add(Jerry);
            context.Users.Add(Merry);

            context.SaveChanges();

            var JerryMessage = new Message()
            {
                Content = "Hi I am Jerry",
                Sender = Jerry,
                SenderId = Jerry.Id
            };

            var MerryMessage = new Message()
            {
                Content = "Hi I am Merry",
                Sender = Merry,
                SenderId = Merry.Id
            };

            context.Messages.Add(JerryMessage);
            context.Messages.Add(MerryMessage);

            context.SaveChanges();
        }
    }
}

    
