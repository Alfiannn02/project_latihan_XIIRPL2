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

namespace project_latihan_XIIRPL2
{
    public partial class Peminjaman : Form
    {

        string koneksi = "server=localhost;database=db_perpustakaan;uid=root;pwd=;";
        public Peminjaman()
        {
            InitializeComponent();
        }

        private void Clear()
        {
            txtIDPeminjaman.Clear();

            if (cmdID_Buku.Items.Count > 0)
                cmdID_Buku.SelectedIndex = -1;

            if (cmdID_anggota.Items.Count > 0)
                cmdID_anggota.SelectedIndex = -1;

            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;

            txtIDPeminjaman.Focus();
        }

        private void LoadBuku()
        {
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                conn.Open();
                string query = "SELECT Id, Judul From buku";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmdID_Buku.DataSource = dt;
                cmdID_Buku.DisplayMember = "Judul";
                cmdID_Buku.ValueMember = "Id";
            }
        }

        private void LoadAnggota()
        {
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                conn.Open();
                string query = "SELECT id_anggota, nama FROM anggota";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmdID_anggota.DataSource = dt;
                cmdID_anggota.DisplayMember = "nama";
                cmdID_anggota.ValueMember = "id_anggota";
            }
        }

        private void TampilData()
        {
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                conn.Open();
                string query = "SELECT p.id_peminjam, b.Judul, a.nama, p.tanggal_kembali " +
                    "FROM peminjam p " +
                    "JOIN buku b ON p.Id = b.Id " +
                    "JOIN anggota a ON p.id_anggota = a.id_anggota";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvpeminjaman.DataSource = dt;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Peminjaman_Load(object sender, EventArgs e)
        {
            LoadBuku();
            LoadAnggota();
            TampilData();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO peminjam (id_peminjam, Id, id_anggota, tanggal_pinjam, tanggal_kembali)" +
                        "VALUES (@id_peminjam, @Id, @id_anggota, @tanggal_pinjam, @tanggal_kembali)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_peminjam", txtIDPeminjaman.Text);
                    cmd.Parameters.AddWithValue("@Id", cmdID_Buku.SelectedValue);
                    cmd.Parameters.AddWithValue("@id_anggota", cmdID_anggota.SelectedValue);
                    cmd.Parameters.AddWithValue("@tanggal_pinjam", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@tanggal_kembali", dateTimePicker2.Value.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Data peminjaman berhasil disimpan!!");
                    TampilData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal simpan data: " + ex.Message);
                }
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvpeminjaman.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang mau dihapus!!");
                return;
            }
            string id_peminjam = dgvpeminjaman.SelectedRows[0].Cells["id_peminjam"].Value.ToString();

            using (MySqlConnection conn = new MySqlConnection(koneksi))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM peminjam WHERE id_peminjam=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id_peminjam);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("data berhasil dihapus!!");
                    TampilData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal hapus data: " + ex.Message);
                }
            }
        }
    }
}
