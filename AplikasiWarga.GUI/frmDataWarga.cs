using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AplikasiWarga.GUI
{
    public partial class frmDataWarga : Form
    {
        private DatabaseManager dbManager;
        private string selectedNIK = string.Empty;

        private TextBox? txtNIK, txtNamaLengkap, txtAlamat, txtPekerjaan;
        private DateTimePicker? dtpTanggalLahir;
        private ComboBox? cmbJenisKelamin, cmbStatusPerkawinan;
        private Button? btnSimpan, btnReset, btnHapus;
        private DataGridView? dgvWarga;

        public frmDataWarga()
        {
            dbManager = new DatabaseManager();
            BuildUI();
            LoadDataToGrid();
        }

        private void BuildUI()
        {
            this.Text = "Pencatatan Data Warga";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            GroupBox grpDataWarga = new GroupBox
            {
                Text = "Data Warga",
                Location = new Point(10, 10),
                Size = new Size(760, 250)
            };
            this.Controls.Add(grpDataWarga);

            int startY = 25, lblX = 15, txtX = 150, spacingY = 30;

            AddLabel(grpDataWarga, "NIK:", new Point(lblX, startY));
            txtNIK = AddTextBox(grpDataWarga, new Point(txtX, startY));

            startY += spacingY;
            AddLabel(grpDataWarga, "Nama Lengkap:", new Point(lblX, startY));
            txtNamaLengkap = AddTextBox(grpDataWarga, new Point(txtX, startY));

            startY += spacingY;
            AddLabel(grpDataWarga, "Tanggal Lahir:", new Point(lblX, startY));
            dtpTanggalLahir = new DateTimePicker { Location = new Point(txtX, startY) };
            grpDataWarga.Controls.Add(dtpTanggalLahir);

            startY += spacingY;
            AddLabel(grpDataWarga, "Jenis Kelamin:", new Point(lblX, startY));
            cmbJenisKelamin = AddComboBox(grpDataWarga, new Point(txtX, startY), new[] { "Laki-laki", "Perempuan" });

            startY += spacingY;
            AddLabel(grpDataWarga, "Alamat:", new Point(lblX, startY));
            txtAlamat = AddTextBox(grpDataWarga, new Point(txtX, startY), true);
            txtAlamat.Size = new Size(200, 50);

            startY = 25; lblX = 400; txtX = 550;
            AddLabel(grpDataWarga, "Pekerjaan:", new Point(lblX, startY));
            txtPekerjaan = AddTextBox(grpDataWarga, new Point(txtX, startY));

            startY += spacingY;
            AddLabel(grpDataWarga, "Status Perkawinan:", new Point(lblX, startY));
            cmbStatusPerkawinan = AddComboBox(grpDataWarga, new Point(txtX, startY), new[] { "Belum Kawin", "Kawin", "Cerai Hidup", "Cerai Mati" });

            btnSimpan = AddButton("Simpan", new Point(10, 270), btnSimpan_Click);
            btnReset = AddButton("Reset Form", new Point(120, 270), btnReset_Click);
            btnHapus = AddButton("Hapus", new Point(230, 270), btnHapus_Click);

            dgvWarga = new DataGridView
            {
                Location = new Point(10, 310),
                Size = new Size(760, 240),
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            dgvWarga.CellClick += dgvWarga_CellClick;
            this.Controls.Add(dgvWarga);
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

        private ComboBox AddComboBox(Control parent, Point location, string[] items)
        {
            var cmb = new ComboBox
            {
                Location = location,
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmb.Items.AddRange(items);
            parent.Controls.Add(cmb);
            return cmb;
        }

        private Button AddButton(string text, Point location, EventHandler clickHandler)
        {
            var btn = new Button { Text = text, Location = location, Size = new Size(100, 25) };
            btn.Click += clickHandler;
            this.Controls.Add(btn);
            return btn;
        }

        private void LoadDataToGrid()
        {
            dgvWarga.DataSource = dbManager.GetAllWarga();
            dgvWarga.AutoResizeColumns();
            dgvWarga.ClearSelection();
            selectedNIK = string.Empty;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNIK.TextLength > 16)
            {
                MessageBox.Show("NIK harus 16 digit.");
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(txtNamaLengkap.Text, @"\d"))
            {
                MessageBox.Show("Nama tidak boleh mengandung angka.");
                return;
            }

            bool success = dbManager.SaveWarga(
                txtNIK.Text.Trim(),
                txtNamaLengkap.Text.Trim(),
                dtpTanggalLahir.Value,
                cmbJenisKelamin.Text,
                txtAlamat.Text.Trim(),
                txtPekerjaan.Text.Trim(),
                cmbStatusPerkawinan.Text
            );

            if (success)
            {
                MessageBox.Show("Data warga berhasil disimpan.");
                LoadDataToGrid();
                ResetForm();
            }
        }

        private void btnReset_Click(object sender, EventArgs e) => ResetForm();

        private void ResetForm()
        {
            txtNIK.Text = "";
            txtNamaLengkap.Text = "";
            txtAlamat.Text = "";
            txtPekerjaan.Text = "";
            cmbJenisKelamin.SelectedIndex = -1;
            cmbStatusPerkawinan.SelectedIndex = -1;
            dtpTanggalLahir.Value = DateTime.Now;
            selectedNIK = "";
            btnHapus.Enabled = false;
        }

        private void dgvWarga_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvWarga.Rows[e.RowIndex];
                selectedNIK = row.Cells["NIK"].Value.ToString();
                txtNIK.Text = selectedNIK;
                txtNamaLengkap.Text = row.Cells["NamaLengkap"].Value.ToString();
                dtpTanggalLahir.Value = Convert.ToDateTime(row.Cells["TanggalLahir"].Value);
                cmbJenisKelamin.Text = row.Cells["JenisKelamin"].Value.ToString();
                txtAlamat.Text = row.Cells["Alamat"].Value.ToString();
                txtPekerjaan.Text = row.Cells["Pekerjaan"].Value.ToString();
                cmbStatusPerkawinan.Text = row.Cells["StatusPerkawinan"].Value.ToString();
                btnHapus.Enabled = true;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedNIK))
            {
                var confirm = MessageBox.Show("Yakin hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    bool success = dbManager.DeleteWarga(selectedNIK);
                    if (success)
                    {
                        MessageBox.Show("Data warga berhasil dihapus.");
                        LoadDataToGrid();
                        ResetForm();
                    }
                }
            }
        }
    }
}