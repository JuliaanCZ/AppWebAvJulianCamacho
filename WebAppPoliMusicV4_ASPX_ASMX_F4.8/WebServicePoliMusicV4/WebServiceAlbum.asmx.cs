using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceAlbum : WebService
    {

        [WebMethod]
        public List<Album> Read()
        {
            return Db.Read("SELECT ID_ALBUM, TITLE_ALBUM, RELEASE_YEAR, ALBUM_IMAGE_PATH FROM dbo.TBL_ALBUM ORDER BY ID_ALBUM", reader => new Album
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                ReleaseYear = Db.Nullable<int>(reader, 2),
                ImagePath = Db.OptionalText(reader, 3)
            });
        }

        [WebMethod]
        public int Create(string title, int? releaseYear, string imagePath)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_ALBUM (TITLE_ALBUM, RELEASE_YEAR, ALBUM_IMAGE_PATH) " +
                "VALUES (@title, @releaseYear, @imagePath)",
                Db.Text("@title", title, 50, required: true),
                Db.Integer("@releaseYear", releaseYear),
                Db.Text("@imagePath", imagePath, 255));
        }

        [WebMethod]
        public int Update(int idAlbum, string title, int? releaseYear, string imagePath)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_ALBUM SET TITLE_ALBUM = @title, RELEASE_YEAR = @releaseYear, ALBUM_IMAGE_PATH = @imagePath " +
                "WHERE ID_ALBUM = @idAlbum",
                Db.Integer("@idAlbum", idAlbum),
                Db.Text("@title", title, 50, required: true),
                Db.Integer("@releaseYear", releaseYear),
                Db.Text("@imagePath", imagePath, 255));
        }

        [WebMethod]
        public int Delete(int idAlbum)
        {
            return Db.Execute("DELETE FROM dbo.TBL_ALBUM WHERE ID_ALBUM = @idAlbum", Db.Integer("@idAlbum", idAlbum));
        }

    }
}
