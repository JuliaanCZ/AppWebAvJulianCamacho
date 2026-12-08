using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebAppPoliMusicV4.ServiceReferenceSong;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                return;

            using (var service = new WebServiceSong())
            {
                service.Url = ConfigurationManager.AppSettings["WebServiceSongUrl"];
                service.Timeout = 10000;
                BindSongs(service);
                BindSongDataSet(service);
            }
        }

        private void BindSongs(WebServiceSong service)
        {
            gridViewSong.DataSource = service.Read() ?? new ServiceReferenceSong.Song[0];
            gridViewSong.DataBind();
            if (gridViewSong.HeaderRow != null)
                gridViewSong.HeaderRow.TableSection = TableRowSection.TableHeader;
        }

        private void BindSongDataSet(WebServiceSong service)
        {
            using (DataSet songs = service.ReadDataSet())
            {
                gridViewSong1.DataSource = songs != null && songs.Tables.Count > 0
                    ? songs.Tables[0]
                    : new DataTable();
                gridViewSong1.DataBind();
                if (gridViewSong1.HeaderRow != null)
                    gridViewSong1.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
        }

        protected string RenderAudio(object path, object name)
        {
            string fileName = Path.GetFileName(Convert.ToString(path));
            if (string.IsNullOrEmpty(fileName) || !File.Exists(Server.MapPath("~/SongFiles/" + fileName)))
                return "<span>Audio no disponible</span>";

            string source = HttpUtility.HtmlAttributeEncode(ResolveUrl("~/SongFiles/" + Uri.EscapeDataString(fileName)));
            string label = HttpUtility.HtmlAttributeEncode("Reproducir " + Convert.ToString(name));
            return "<audio controls preload=\"none\" aria-label=\"" + label + "\" src=\"" + source +
                "\">Tu navegador no admite audio HTML5.</audio>";
        }
    }
}
