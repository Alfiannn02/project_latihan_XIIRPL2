namespace project_latihan_XIIRPL2
{
    partial class Anggota
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblIdAnggota = new System.Windows.Forms.Label();
            this.lblNama = new System.Windows.Forms.Label();
            this.lblAlamat = new System.Windows.Forms.Label();
            this.lbljk = new System.Windows.Forms.Label();
            this.lbltgl = new System.Windows.Forms.Label();
            this.lbltlpn = new System.Windows.Forms.Label();
            this.lblJurusan = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.txtAlamat = new System.Windows.Forms.TextBox();
            this.RDLaki = new System.Windows.Forms.RadioButton();
            this.RDPerempuan = new System.Windows.Forms.RadioButton();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txttlpn = new System.Windows.Forms.TextBox();
            this.cmdJurusan = new System.Windows.Forms.ComboBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblIdAnggota
            // 
            this.lblIdAnggota.AutoSize = true;
            this.lblIdAnggota.Location = new System.Drawing.Point(86, 57);
            this.lblIdAnggota.Name = "lblIdAnggota";
            this.lblIdAnggota.Size = new System.Drawing.Size(91, 20);
            this.lblIdAnggota.TabIndex = 0;
            this.lblIdAnggota.Text = "Id_anggota";
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new System.Drawing.Point(86, 91);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(51, 20);
            this.lblNama.TabIndex = 1;
            this.lblNama.Text = "Nama";
            // 
            // lblAlamat
            // 
            this.lblAlamat.AutoSize = true;
            this.lblAlamat.Location = new System.Drawing.Point(86, 125);
            this.lblAlamat.Name = "lblAlamat";
            this.lblAlamat.Size = new System.Drawing.Size(59, 20);
            this.lblAlamat.TabIndex = 2;
            this.lblAlamat.Text = "Alamat";
            // 
            // lbljk
            // 
            this.lbljk.AutoSize = true;
            this.lbljk.Location = new System.Drawing.Point(86, 177);
            this.lbljk.Name = "lbljk";
            this.lbljk.Size = new System.Drawing.Size(106, 20);
            this.lbljk.TabIndex = 3;
            this.lbljk.Text = "Jenis Kelamin";
            // 
            // lbltgl
            // 
            this.lbltgl.AutoSize = true;
            this.lbltgl.Location = new System.Drawing.Point(86, 245);
            this.lbltgl.Name = "lbltgl";
            this.lbltgl.Size = new System.Drawing.Size(105, 20);
            this.lbltgl.TabIndex = 4;
            this.lbltgl.Text = "Tanggal Lahir";
            // 
            // lbltlpn
            // 
            this.lbltlpn.AutoSize = true;
            this.lbltlpn.Location = new System.Drawing.Point(86, 281);
            this.lbltlpn.Name = "lbltlpn";
            this.lbltlpn.Size = new System.Drawing.Size(66, 20);
            this.lbltlpn.TabIndex = 5;
            this.lbltlpn.Text = "Telepon";
            // 
            // lblJurusan
            // 
            this.lblJurusan.AutoSize = true;
            this.lblJurusan.Location = new System.Drawing.Point(86, 321);
            this.lblJurusan.Name = "lblJurusan";
            this.lblJurusan.Size = new System.Drawing.Size(66, 20);
            this.lblJurusan.TabIndex = 6;
            this.lblJurusan.Text = "Jurusan";
            this.lblJurusan.Click += new System.EventHandler(this.lblJurusan_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(245, 57);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(200, 26);
            this.txtID.TabIndex = 7;
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(245, 91);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(200, 26);
            this.txtNama.TabIndex = 8;
            // 
            // txtAlamat
            // 
            this.txtAlamat.Location = new System.Drawing.Point(245, 125);
            this.txtAlamat.Name = "txtAlamat";
            this.txtAlamat.Size = new System.Drawing.Size(200, 26);
            this.txtAlamat.TabIndex = 9;
            // 
            // RDLaki
            // 
            this.RDLaki.AutoSize = true;
            this.RDLaki.Location = new System.Drawing.Point(245, 175);
            this.RDLaki.Name = "RDLaki";
            this.RDLaki.Size = new System.Drawing.Size(99, 24);
            this.RDLaki.TabIndex = 10;
            this.RDLaki.TabStop = true;
            this.RDLaki.Text = "Laki - laki";
            this.RDLaki.UseVisualStyleBackColor = true;
            // 
            // RDPerempuan
            // 
            this.RDPerempuan.AutoSize = true;
            this.RDPerempuan.Location = new System.Drawing.Point(245, 206);
            this.RDPerempuan.Name = "RDPerempuan";
            this.RDPerempuan.Size = new System.Drawing.Size(116, 24);
            this.RDPerempuan.TabIndex = 11;
            this.RDPerempuan.TabStop = true;
            this.RDPerempuan.Text = "Perempuan";
            this.RDPerempuan.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(245, 245);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 26);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // txttlpn
            // 
            this.txttlpn.Location = new System.Drawing.Point(245, 278);
            this.txttlpn.Name = "txttlpn";
            this.txttlpn.Size = new System.Drawing.Size(189, 26);
            this.txttlpn.TabIndex = 13;
            // 
            // cmdJurusan
            // 
            this.cmdJurusan.FormattingEnabled = true;
            this.cmdJurusan.Items.AddRange(new object[] {
            "RPL",
            "TKJ",
            "MM",
            "DKV",
            "OTKP"});
            this.cmdJurusan.Location = new System.Drawing.Point(245, 321);
            this.cmdJurusan.Name = "cmdJurusan";
            this.cmdJurusan.Size = new System.Drawing.Size(189, 28);
            this.cmdJurusan.TabIndex = 14;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(131, 381);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(75, 33);
            this.btnSimpan.TabIndex = 15;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(245, 381);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(75, 33);
            this.btnHapus.TabIndex = 16;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnKeluar
            // 
            this.btnKeluar.Location = new System.Drawing.Point(357, 381);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(75, 33);
            this.btnKeluar.TabIndex = 17;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = true;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(517, 91);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(817, 258);
            this.dataGridView1.TabIndex = 18;
            // 
            // Anggota
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1591, 667);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.cmdJurusan);
            this.Controls.Add(this.txttlpn);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.RDPerempuan);
            this.Controls.Add(this.RDLaki);
            this.Controls.Add(this.txtAlamat);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblJurusan);
            this.Controls.Add(this.lbltlpn);
            this.Controls.Add(this.lbltgl);
            this.Controls.Add(this.lbljk);
            this.Controls.Add(this.lblAlamat);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.lblIdAnggota);
            this.Name = "Anggota";
            this.Text = "Anggota";
            this.Load += new System.EventHandler(this.Anggota_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIdAnggota;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblAlamat;
        private System.Windows.Forms.Label lbljk;
        private System.Windows.Forms.Label lbltgl;
        private System.Windows.Forms.Label lbltlpn;
        private System.Windows.Forms.Label lblJurusan;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtAlamat;
        private System.Windows.Forms.RadioButton RDLaki;
        private System.Windows.Forms.RadioButton RDPerempuan;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txttlpn;
        private System.Windows.Forms.ComboBox cmdJurusan;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}