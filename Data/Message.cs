using MiniSocialWeb.Data;

namespace MiniSocialWeb.Data
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;

        public int SenderId { get; set; }
        public User Sender { get; set; }
    }
}
