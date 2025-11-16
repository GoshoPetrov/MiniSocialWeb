using System.Collections.Generic;

namespace MiniSocialWeb.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<Friend> Friends { get; set; } = new List<Friend>();
    }
}
