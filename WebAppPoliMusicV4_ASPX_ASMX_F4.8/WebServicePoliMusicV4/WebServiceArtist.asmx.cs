using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceArtist : WebService
    {

        [WebMethod]
        public List<Artist> Read()
        {
            return Db.Read("SELECT ID_ARTIST, ARTIST_NAME, ARTIST_LASTNAME, ARTIST_IMAGE FROM dbo.TBL_ARTIST ORDER BY ID_ARTIST", reader => new Artist
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                LastName = Db.OptionalText(reader, 2),
                Image = Db.OptionalText(reader, 3)
            });
        }

        [WebMethod]
        public int Create(string name, string lastName, string image)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_ARTIST (ARTIST_NAME, ARTIST_LASTNAME, ARTIST_IMAGE) " +
                "VALUES (@name, @lastName, @image)",
                Db.Text("@name", name, 100, required: true),
                Db.Text("@lastName", lastName, 100),
                Db.Text("@image", image, 255));
        }

        [WebMethod]
        public int Update(int idArtist, string name, string lastName, string image)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_ARTIST SET ARTIST_NAME = @name, ARTIST_LASTNAME = @lastName, ARTIST_IMAGE = @image " +
                "WHERE ID_ARTIST = @idArtist",
                Db.Integer("@idArtist", idArtist),
                Db.Text("@name", name, 100, required: true),
                Db.Text("@lastName", lastName, 100),
                Db.Text("@image", image, 255));
        }

        [WebMethod]
        public int Delete(int idArtist)
        {
            return Db.Execute("DELETE FROM dbo.TBL_ARTIST WHERE ID_ARTIST = @idArtist", Db.Integer("@idArtist", idArtist));
        }

    }
}
