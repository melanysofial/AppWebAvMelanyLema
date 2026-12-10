using System.ComponentModel.DataAnnotations;

namespace WebApiPoliMusicRestXMLV4.Models
{
    public class Song
    {
        public int IdSong { get; set; }

        [Required]
        [StringLength(50)]
        public string SongName { get; set; }

        [Required]
        [StringLength(255)]
        public string SongPath { get; set; }

        public int? Plays { get; set; }
    }
}
