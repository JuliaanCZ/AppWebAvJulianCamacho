using System;

namespace WebServicePoliMusicV4.Entities
{
    public class Playlist
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public DateTime CreationDate { get; set; }
        public int Type { get; set; }
        public string Photo { get; set; }
    }
}
