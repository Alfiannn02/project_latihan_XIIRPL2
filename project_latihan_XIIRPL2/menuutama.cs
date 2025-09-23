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
    public partial class menuutama : Form
    {
        public menuutama()
        {
            InitializeComponent();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bukuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Loading");
            Anggota f = new Anggota();
            f.ShowDialog();
            this.Hide();
        }
    }
}
