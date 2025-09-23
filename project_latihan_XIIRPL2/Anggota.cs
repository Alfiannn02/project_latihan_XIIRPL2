using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace project_latihan_XIIRPL2
{
    public partial class Anggota : Form
    {
        string koneksi =
            "server=localhost;" +
            "database=db_perpustakaan" +
            ";uid=root;" +
            "pwd=;";
        public Anggota()
        {
            InitializeComponent();
        }

        private void Clear()
        {
            txtID.Focus();
            txtID.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txttlpn.Clear();
            cmdJurusan.SelectedIndex = -1;
            RDLaki.Checked = false;
            RDPerempuan.Checked = false;
        }

        private void Tampildata()
        {
            MySqlConnection conn = new MySqlConnection(koneksi);
            try
            {
                conn.Open();
                string query = "SELECT * FROM anggota";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data:" + ex.Message);
            }
            finally
            { conn.Close(); }
        }

        private void lblJurusan_Click(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string jk = RDLaki.Checked ? "Laki-Laki" : "Perempuan";
            MySqlConnection conn = new MySqlConnection(koneksi);

            if (string.IsNullOrEmpty(txtID.Text) ||
                    string.IsNullOrEmpty(txtNama.Text) ||
                    string.IsNullOrEmpty(txtAlamat.Text) ||
                    string.IsNullOrEmpty(txttlpn.Text) ||
                    string.IsNullOrEmpty(RDLaki.Text) ||
                    string.IsNullOrEmpty(RDPerempuan.Text) ||
                    string.IsNullOrEmpty(dateTimePicker1.Text) ||
                    string.IsNullOrEmpty(cmdJurusan.Text))
            {
                MessageBox.Show("Semua field harus diisi");
                txtID.Focus();
                return;
            }

            try
            {
                conn.Open();
                string query = "INSERT INTO anggota(id_anggota, nama, alamat, jenis_kelamin, tanggal_lahir, telepon, jurusan)" +
                    "VALUES (@id_anggota, @nama, @alamat , @jenis_kelamin, @tanggal_lahir, @telepon, @jurusan)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_anggota", txtID.Text);
                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@jenis_kelamin", jk);
                cmd.Parameters.AddWithValue("@tanggal_lahir", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@telepon", txttlpn.Text);
                cmd.Parameters.AddWithValue("@jurusan", cmdJurusan.Text);
                cmd.ExecuteNonQuery();
                Clear();
                Tampildata();
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang mau anda hapus terlebih dahulu!");
                return;
            }

            MySqlConnection conn = new MySqlConnection(koneksi);
            try
            {
                conn.Open();
                string query = "DELETE FROM anggota WHERE id_anggota =@id_anggota";
                string idAnggotaToDelete = dataGridView1.SelectedRows[0].Cells["id_anggota"].Value.ToString();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_anggota", idAnggotaToDelete);
                cmd.ExecuteNonQuery();
                Tampildata();
                MessageBox.Show("Data berhasil dihapus");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data:" + ex.Message);
            }
            finally
            { conn.Close(); }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Anggota_Load(object sender, EventArgs e)
        {
            Tampildata();
        }
    }
}
