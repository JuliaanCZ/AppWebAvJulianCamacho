using System;
using System.Security.Cryptography;
using System.Text;
using System.Web.Services.Protocols;
using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceUser : WebService
    {

        [WebMethod]
        public List<User> Read()
        {
            return Db.Read("SELECT ID_USER, USERNAME, EMAIL, BIRTHDAY, USER_PHOTO, USER_TYPE FROM dbo.TBL_USER ORDER BY ID_USER", reader => new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                Birthday = Db.Nullable<DateTime>(reader, 3),
                Photo = Db.OptionalText(reader, 4),
                Type = reader.GetInt32(5)
            });
        }

        [WebMethod]
        public int Create(string username, string password, string email, DateTime? birthday, string photo, int type)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_USER (USERNAME, [PASSWORD], EMAIL, BIRTHDAY, USER_PHOTO, USER_TYPE) " +
                "VALUES (@username, @password, @email, @birthday, @photo, @type)",
                Db.Text("@username", username, 50, required: true),
                Db.Text("@password", HashPassword(password), 50, required: true),
                Db.Text("@email", email, 50, required: true),
                Db.Date("@birthday", birthday),
                Db.Text("@photo", photo, 255),
                Db.Integer("@type", type));
        }

        [WebMethod]
        public int Update(int idUser, string username, string password, string email, DateTime? birthday, string photo, int type)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_USER SET USERNAME = @username, [PASSWORD] = @password, EMAIL = @email, BIRTHDAY = @birthday, USER_PHOTO = @photo, USER_TYPE = @type " +
                "WHERE ID_USER = @idUser",
                Db.Integer("@idUser", idUser),
                Db.Text("@username", username, 50, required: true),
                Db.Text("@password", HashPassword(password), 50, required: true),
                Db.Text("@email", email, 50, required: true),
                Db.Date("@birthday", birthday),
                Db.Text("@photo", photo, 255),
                Db.Integer("@type", type));
        }

        [WebMethod]
        public int Delete(int idUser)
        {
            return Db.Execute("DELETE FROM dbo.TBL_USER WHERE ID_USER = @idUser", Db.Integer("@idUser", idUser));
        }

        private static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new SoapException("La contraseña es obligatoria.", SoapException.ClientFaultCode);

            // Conserva el formato que usa el inicio de sesión de PoliMusic V3.
            using (var sha1 = SHA1.Create())
                return BitConverter.ToString(sha1.ComputeHash(Encoding.UTF8.GetBytes(password))).Replace("-", "");
        }
    }
}
