using System.Data;
using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceSong : WebService
    {
        private const string SelectSongs = "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM dbo.TBL_SONG ORDER BY ID_SONG";

        [WebMethod]
        public List<Song> Read()
        {
            return Db.Read(SelectSongs, reader => new Song
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Path = reader.GetString(2),
                Plays = Db.Nullable<int>(reader, 3)
            });
        }

        [WebMethod]
        public int Create(string name, string path)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) " +
                "VALUES (@name, @path)",
                Db.Text("@name", name, 50, required: true),
                Db.Text("@path", path, 255, required: true));
        }

        [WebMethod]
        public int Update(int idSong, string name, string path)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_SONG SET SONG_NAME = @name, SONG_PATH = @path " +
                "WHERE ID_SONG = @idSong",
                Db.Integer("@idSong", idSong),
                Db.Text("@name", name, 50, required: true),
                Db.Text("@path", path, 255, required: true));
        }

        [WebMethod]
        public int Delete(int idSong)
        {
            return Db.Execute("DELETE FROM dbo.TBL_SONG WHERE ID_SONG = @idSong", Db.Integer("@idSong", idSong));
        }

        [WebMethod]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectSongs, "TBL_SONG");
        }
    }
}
