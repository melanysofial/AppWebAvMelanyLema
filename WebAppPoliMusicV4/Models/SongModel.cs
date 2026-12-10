using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAppPoliMusicV4.Models
{
    public class SongModel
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