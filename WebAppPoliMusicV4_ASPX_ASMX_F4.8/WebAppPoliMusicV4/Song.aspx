<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" Title="Song" %>
<asp:Content ID="SongContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Canciones</h1>
    <p class="description">Datos obtenidos del servicio SOAP + XML</p>

    <section aria-labelledby="songListHeading">
        <h2 id="songListHeading">Listado de canciones</h2>
        <div class="table-scroll" tabindex="0" role="region" aria-labelledby="songListHeading">
            <asp:GridView ID="gridViewSong" runat="server" CssClass="song-table"
                AutoGenerateColumns="False" UseAccessibleHeader="True"
                EmptyDataText="No hay canciones registradas.">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Name" HeaderText="Canción" />
                    <asp:BoundField DataField="Path" HeaderText="Archivo" />
                    <asp:BoundField DataField="Plays" HeaderText="Reproducciones" NullDisplayText="—" />
                </Columns>
            </asp:GridView>
        </div>
    </section>

    <section aria-labelledby="playerHeading">
        <h2 id="playerHeading">Reproductor</h2>
        <div class="table-scroll" tabindex="0" role="region" aria-labelledby="playerHeading">
            <asp:GridView ID="gridViewSong1" runat="server" CssClass="song-table player-table"
                AutoGenerateColumns="False" DataKeyNames="ID_SONG" UseAccessibleHeader="True"
                EmptyDataText="No hay canciones registradas.">
                <Columns>
                    <asp:BoundField DataField="ID_SONG" HeaderText="ID" />
                    <asp:BoundField DataField="SONG_NAME" HeaderText="Canción" />
                    <asp:TemplateField HeaderText="Audio">
                        <ItemTemplate>
                            <%# RenderAudio(Eval("SONG_PATH"), Eval("SONG_NAME")) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
