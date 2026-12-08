using System.Collections.Generic;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceCatalog : WebService
    {

        [WebMethod]
        public List<Catalog> Read()
        {
            return Db.Read("SELECT ID_CATALOG, COD_CATALOG_PARENT, COD_CATALOG, [VALUE] FROM dbo.TBL_CATALOG ORDER BY ID_CATALOG", reader => new Catalog
            {
                Id = reader.GetInt32(0),
                ParentCode = Db.OptionalText(reader, 1),
                Code = Db.OptionalText(reader, 2),
                Value = reader.GetString(3)
            });
        }

        [WebMethod]
        public int Create(string parentCode, string code, string value)
        {
            return Db.Execute(
                "INSERT INTO dbo.TBL_CATALOG (COD_CATALOG_PARENT, COD_CATALOG, [VALUE]) " +
                "VALUES (@parentCode, @code, @value)",
                Db.Text("@parentCode", parentCode, 8),
                Db.Text("@code", code, 8),
                Db.Text("@value", value, 255, required: true));
        }

        [WebMethod]
        public int Update(int idCatalog, string parentCode, string code, string value)
        {
            return Db.Execute(
                "UPDATE dbo.TBL_CATALOG SET COD_CATALOG_PARENT = @parentCode, COD_CATALOG = @code, [VALUE] = @value " +
                "WHERE ID_CATALOG = @idCatalog",
                Db.Integer("@idCatalog", idCatalog),
                Db.Text("@parentCode", parentCode, 8),
                Db.Text("@code", code, 8),
                Db.Text("@value", value, 255, required: true));
        }

        [WebMethod]
        public int Delete(int idCatalog)
        {
            return Db.Execute("DELETE FROM dbo.TBL_CATALOG WHERE ID_CATALOG = @idCatalog", Db.Integer("@idCatalog", idCatalog));
        }

    }
}
