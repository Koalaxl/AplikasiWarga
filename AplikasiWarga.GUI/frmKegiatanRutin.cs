using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace AplikasiWarga.GUI
{
    public partial class frmKegiatanRutin : Form
    {
        private DatabaseManager dbManager;
        private int selectedKegiatanId = 0;

        private ComboBox? cmbWarga;
        private TextBox? txtNamaKegiatan, txtKeterangan;
        private DateTimePicker? dtpTanggalKegiatan;
        private Button? btnSimpan, btnReset, btnHapus, btnUbah;
        private DataGridView? dgvKegiatan;

        public frmKegiatanRutin()
        {
        
            dbManager = new DatabaseManager();
            BuildUI();
            LoadComboBoxWarga();
            LoadDataToGrid();
        }

        private void BuildUI()
        {
            this.Text = "Pencatatan Kegiatan Rutin";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            GroupBox grp = new GroupBox { Text = "Input Kegiatan", Location = new Point(10, 10), Size = new Size(760, 180) };
            this.Controls.Add(grp);

            int startY = 25, lblX = 15, txtX = 150, spacingY = 30;

            AddLabel(grp, "NIK/Nama Warga:", new Point(lblX, startY));
            cmbWarga = AddComboBox(grp, new Point(txtX, startY));

            startY += spacingY;
            AddLabel(grp, "Nama Kegiatan:", new Point(lblX, startY));
            txtNamaKegiatan = AddTextBox(grp, new Point(txtX, startY));

            startY += spacingY;
            AddLabel(grp, "Tanggal Kegiatan:", new Point(lblX, startY));
            dtpTanggalKegiatan = new DateTimePicker { Location = new Point(txtX, startY) };
            grp.Controls.Add(dtpTanggalKegiatan);

            startY += spacingY;
            AddLabel(grp, "Keterangan:", new Point(lblX, startY));
            txtKeterangan = AddTextBox(grp, new Point(txtX, startY), true);
            txtKeterangan.Size = new Size(200, 50);

            btnSimpan = AddButton("Simpan", new Point(10, 200), btnSimpan_Click);
            btnReset = AddButton("Reset", new Point(120, 200), btnReset_Click);
            btnHapus = AddButton("Hapus", new Point(230, 200), btnHapus_Click);
            btnUbah = AddButton("Ubah", new Point(340, 200), btnUbah_Click);

            dgvKegiatan = new DataGridView
            {
                Location = new Point(10, 240),
                Size = new Size(760, 300),
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            dgvKegiatan.CellClick += dgvKegiatan_CellClick;
            this.Controls.Add(dgvKegiatan);
        }

        private Label AddLabel(Control parent, string text, Point location)
        {
            var lbl = new Label { Text = text, Location = location, AutoSize = true };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(Control parent, Point location, bool multiLine = false)
        {
            var txt = new TextBox { Location = location, Width = 200, Multiline = multiLine };
            parent.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddComboBox(Control parent, Point location)
        {
            var cmb = new ComboBox { Location = location, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            parent.Controls.Add(cmb);
            return cmb;
        }

        private Button AddButton(string text, Point location, EventHandler handler)
        {
            var btn = new Button { Text = text, Location = location, Size = new Size(100, 25) };
            btn.Click += handler;
            this.Controls.Add(btn);
            return btn;
        }

        private void LoadComboBoxWarga()
        {
            var list = dbManager.GetWargaForComboBox();
            cmbWarga.Items.Clear();
            foreach (var item in list)
            {
                cmbWarga.Items.Add($"{item.Item1} - {item.Item2}");
            }
        }

        private void LoadDataToGrid()
        {
            dgvKegiatan.DataSource = dbManager.GetAllKegiatan();
            dgvKegiatan.AutoResizeColumns();
            dgvKegiatan.ClearSelection();
            selectedKegiatanId = 0;
            btnHapus.Enabled = false;
            btnUbah.Enabled = false;
        }

        private void ResetForm()
        {
            cmbWarga.SelectedIndex = -1;
            txtNamaKegiatan.Text = "";
            txtKeterangan.Text = "";
            dtpTanggalKegiatan.Value = DateTime.Now;
            selectedKegiatanId = 0;
            btnHapus.Enabled = false;
            btnUbah.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (cmbWarga.SelectedItem == null || string.IsNullOrWhiteSpace(txtNamaKegiatan.Text))
            {
                MessageBox.Show("Isi semua data!", "Peringatan");
                return;
            }

            string nik = cmbWarga.SelectedItem.ToString().Split('-')[0].Trim();
            bool success = dbManager.SaveKegiatan(selectedKegiatanId, nik, txtNamaKegiatan.Text.Trim(), dtpTanggalKegiatan.Value, txtKeterangan.Text.Trim());

            if (success)
            {
                MessageBox.Show("Data disimpan!");
                LoadDataToGrid();
                ResetForm();
            }
        }

        private void btnReset_Click(object sender, EventArgs e) => ResetForm();

        private void dgvKegiatan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvKegiatan.Rows[e.RowIndex];
                selectedKegiatanId = Convert.ToInt32(row.Cells["IdKegiatan"].Value);
                string nik = row.Cells["NIK_Warga"].Value.ToString();
                string nama = row.Cells["NamaLengkap"].Value.ToString();
                cmbWarga.SelectedItem = $"{nik} - {nama}";
                txtNamaKegiatan.Text = row.Cells["NamaKegiatan"].Value.ToString();
                dtpTanggalKegiatan.Value = Convert.ToDateTime(row.Cells["TanggalKegiatan"].Value);
                txtKeterangan.Text = row.Cells["Keterangan"].Value.ToString();
                btnHapus.Enabled = true;
                btnUbah.Enabled = true;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedKegiatanId == 0) return;
            if (MessageBox.Show("Yakin hapus?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (dbManager.DeleteKegiatan(selectedKegiatanId))
                {
                    MessageBox.Show("Berhasil dihapus");
                    LoadDataToGrid();
                    ResetForm();
                }
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (selectedKegiatanId == 0)
            {
                MessageBox.Show("Pilih data yang ingin diubah!");
                return;
            }

            MessageBox.Show("Silakan ubah data, lalu klik Simpan.");
        }
    }
}