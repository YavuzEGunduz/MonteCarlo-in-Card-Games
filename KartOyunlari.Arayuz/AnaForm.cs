namespace KartOyunlari.Arayuz;

// ana pencere, her ekran ayri bir sekme
public class AnaForm : Form
{
    public AnaForm()
    {
        Text = "Kart Oyunları";
        ClientSize = new Size(1180, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        var sekmeler = new TabControl { Dock = DockStyle.Fill };
        Controls.Add(sekmeler);

        var pisti = new TabPage("Pişti");
        pisti.Controls.Add(new PistiEkrani());
        sekmeler.TabPages.Add(pisti);

        var yirmibir = new TabPage("21");
        yirmibir.Controls.Add(new YirmibirEkrani());
        sekmeler.TabPages.Add(yirmibir);

        var ohHell = new TabPage("Oh Hell");
        ohHell.Controls.Add(new OhHellEkrani());
        sekmeler.TabPages.Add(ohHell);

        var turnuva = new TabPage("Turnuva");
        turnuva.Controls.Add(new TurnuvaEkrani());
        sekmeler.TabPages.Add(turnuva);
    }
}