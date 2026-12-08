using System;

namespace WebServicePoliMusicV4.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime? Birthday { get; set; }
        public string Photo { get; set; }
        public int Type { get; set; }
    }
}
