using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

// Las columnas corresponden a la tabla existente del script SQL.
[Table("TBL_SONG")]
public class Song
{
    [Key, Column("ID_SONG")]
    public int IdSong { get; set; }

    [Required, StringLength(50)]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string SongName { get; set; } = "";

    [Required, StringLength(255)]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string SongPath { get; set; } = "";

    [Column("PLAYS")]
    public int? Plays { get; set; }
}
