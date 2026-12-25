namespace KartOyunlari.Arayuz;

// ana pencere, her ekran ayri bir sekme
public class AnaForm : Form
{
    private CheckBox sesKutusu = new CheckBox();

    public AnaForm()
    {
        Text = "Kart Oyunları";
        ClientSize = new Size(1180, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        MinimumSize = new Size(900, 520);
        KeyPreview = true; // F11 her sekmede calissin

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

        // sag ustte, sekmelerin hizasinda ses ac/kapa
        sesKutusu.Text = "Ses";
        sesKutusu.Checked = true;
        sesKutusu.AutoSize = true;
        sesKutusu.CheckedChanged += (s, e) => Ses.Acik = sesKutusu.Checked;
        Controls.Add(sesKutusu);
        sesKutusu.BringToFront();
        SesYeri();
    }

    // Anchor buyuk pencerede kutuyu disari itiyordu, her boyut degisince elle yerlestiriyoruz
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        SesYeri();
    }

    private void SesYeri()
    {
        sesKutusu.Location = new Point(ClientSize.Width - sesKutusu.Width - 10, 2);
    }

    // F11: tam ekran ac/kapa
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode != Keys.F11)
            return;

        if (FormBorderStyle == FormBorderStyle.None)
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            WindowState = FormWindowState.Normal;
        }
        else
        {
            // once normale al, yoksa zaten buyukken gorev cubugu ustte kaliyor
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
        }
    }
}