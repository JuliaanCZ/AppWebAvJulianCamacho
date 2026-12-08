using System;
using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServicePlaylist : WebService
    {

        [WebMethod]
        public List<Playlist> Read()
        {
            return Db.Read("SELECT ID_PLAYLIST, ID_USER, TITLE, CREATION_DATE, TYPE, PHOTO FROM dbo.TBL_PLAYLIST ORDER BY ID_PLAYLIST", reader => new Playlist
            {
                Id = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                Title = reader.GetString(2),
                CreationDate = reader.GetDateTime(3),
                Type = reader.GetInt32(4),
                Photo = Db.OptionalText(reader, 5)
            });
        }

        [WebMethod]
        public int Create(int userId, string title, DateTime creationDate, int type, string photo)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_PLAYLIST (ID_USER, TITLE, CREATION_DATE, TYPE, PHOTO) " +
                "VALUES (@userId, @title, @creationDate, @type, @photo)",
                Db.Integer("@userId", userId),
                Db.Text("@title", title, 50, required: true),
                Db.Date("@creationDate", creationDate),
                Db.Integer("@type", type),
                Db.Text("@photo", photo, 255));
        }

        [WebMethod]
        public int Update(int idPlaylist, int userId, string title, DateTime creationDate, int type, string photo)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_PLAYLIST SET ID_USER = @userId, TITLE = @title, CREATION_DATE = @creationDate, TYPE = @type, PHOTO = @photo " +
                "WHERE ID_PLAYLIST = @idPlaylist",
                Db.Integer("@idPlaylist", idPlaylist),
                Db.Integer("@userId", userId),
                Db.Text("@title", title, 50, required: true),
                Db.Date("@creationDate", creationDate),
                Db.Integer("@type", type),
                Db.Text("@photo", photo, 255));
        }

        [WebMethod]
        public int Delete(int idPlaylist)
        {
            return Db.Execute("DELETE FROM dbo.TBL_PLAYLIST WHERE ID_PLAYLIST = @idPlaylist", Db.Integer("@idPlaylist", idPlaylist));
        }

    }
}
