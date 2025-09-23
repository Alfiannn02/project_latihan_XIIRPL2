using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;
using MySql.Data.MySqlClient;

namespace project_latihan_XIIRPL2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tampilData()
        {
            txtisbn.Text = dgvbuku.SelectedCells[1].Value.ToString();
            txtjudul.Text = dgvbuku.SelectedCells[2].Value.ToString();
            txtpengarang.Text = dgvbuku.SelectedCells[3].Value.ToString();
            txtpenerbit.Text = dgvbuku.SelectedCells[4].Value.ToString();
        }

        private void kosongkanForm()
        {
            txtisbn.Clear();
            txtjudul.Clear();
            txtpenerbit.Clear();
            txtpengarang.Clear();
        }

        private void refreshData()
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=db_perpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "SELECT * FROM buku";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvbuku.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mysql Error dengan info : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void txtisbn_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsimpan_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=db_perpustakaan;uid=root;pwd=;");
            try {
                conn.Open();
                string query = "INSERT INTO buku(isbn, judul, penerbit, pengarang) VALUES(@isbn, @judul, @penerbit, @pengarang)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", txtisbn.Text);
                cmd.Parameters.AddWithValue("@judul", txtjudul.Text);
                cmd.Parameters.AddWithValue("@penerbit", txtpenerbit.Text);
                cmd.Parameters.AddWithValue("@pengarang", txtpengarang.Text);
                cmd.ExecuteNonQuery(); 
                MessageBox.Show("Data Berhasil di Simpan!");
                refreshData();
            } catch (Exception ex){
                MessageBox.Show("Mysql Error dengan info : "+ex.Message);
            } finally {
                conn.Close();
            }
        }

        private void btntampilan_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection("server=localhost;database=db_perpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "SELECT * FROM buku";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvbuku.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mysql Error dengan info : " + ex.Message);
            }
            finally
            {
                conn.Close();
            } 
        }

        private void txtbuku_Click(object sender, EventArgs e)
        {

        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (dgvbuku.CurrentRow == null)
            {
                MessageBox.Show("Pilih data yang akan dihapus");
                return;
            }

            if (MessageBox.Show("Hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                MySqlConnection conn = new MySqlConnection("server=localhost;database=db_perpustakaan;uid=root;pwd=;");
                try
                {
                    conn.Open();
                    string query = "DELETE FROM buku WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", dgvbuku.CurrentRow.Cells["id"].Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil dihapus!");
                    refreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mysql Error dengan info : " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Ini dari event form buku");//
            refreshData();
        }

        private void btntutup_Click(object sender, EventArgs e)
        {
             
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (dgvbuku.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih baris yang ingin diedit dulu ya!!");
                return;
            }

            object cellValue = dgvbuku.SelectedRows[0].Cells["id"].Value;
            if(cellValue == null)
            {
                MessageBox.Show("Data ID tidak ditemukan");
                return;
            }

            string idToupdate = cellValue.ToString() ?? "";

            MySqlConnection conn = new MySqlConnection("server=localhost;database=db_perpustakaan;uid=root;pwd=;");
            try
            {
                conn.Open();
                string query = "INSERT INTO buku(isbn, judul, penerbit, pengarang) VALUES(@isbn, @judul, @penerbit, @pengarang)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@isbn", txtisbn.Text);
                cmd.Parameters.AddWithValue("@judul", txtjudul.Text);
                cmd.Parameters.AddWithValue("@penerbit", txtpenerbit.Text);
                cmd.Parameters.AddWithValue("@pengarang", txtpengarang.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Berhasil di Simpan!");
                refreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mysql Error dengan info : " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

           
        }

        private void dgvbuku_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvbuku_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tampilData();
        } 
    }
}
