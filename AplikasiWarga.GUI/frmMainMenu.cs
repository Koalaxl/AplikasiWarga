using System;
using System.Drawing;
using System.Windows.Forms;

namespace AplikasiWarga.GUI
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Menu Utama Aplikasi";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Button btnDataWarga = new Button
            {
                Text = "Data Warga",
                Location = new Point(100, 50),
                Size = new Size(200, 50)
            };
            btnDataWarga.Click += (s, e) =>
            {
                new frmDataWarga().Show();
            };
            this.Controls.Add(btnDataWarga);

            Button btnKegiatanRutin = new Button
            {
                Text = "Kegiatan Rutin Warga",
                Location = new Point(100, 120),
                Size = new Size(200, 50)
            };
            btnKegiatanRutin.Click += (s, e) =>
            {
                new frmKegiatanRutin().Show();
            };
            this.Controls.Add(btnKegiatanRutin);

            Button btnIuranRutin = new Button
            {
                Text = "Iuran Rutin Warga",
                Location = new Point(100, 190),
                Size = new Size(200, 50)
            };
            btnIuranRutin.Click += (s, e) =>
            {
                new frmIuranRutin().Show();
            };
            this.Controls.Add(btnIuranRutin);
        }
    }
}