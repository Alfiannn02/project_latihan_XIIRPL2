namespace project_latihan_XIIRPL2
{
    partial class Peminjaman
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
            this.lblID = new System.Windows.Forms.Label();
            this.lblanggota_id = new System.Windows.Forms.Label();
            this.lblbuku_id = new System.Windows.Forms.Label();
            this.lbltglpinjam = new System.Windows.Forms.Label();
            this.lbltglkembali = new System.Windows.Forms.Label();
            this.txtIDPeminjaman = new System.Windows.Forms.TextBox();
            this.cmdID_anggota = new System.Windows.Forms.ComboBox();
            this.cmdID_Buku = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.dgvpeminjaman = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvpeminjaman)).BeginInit();
            this.SuspendLayout();
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(57, 93);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(26, 20);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "ID";
            this.lblID.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblanggota_id
            // 
            this.lblanggota_id.AutoSize = true;
            this.lblanggota_id.Location = new System.Drawing.Point(57, 129);
            this.lblanggota_id.Name = "lblanggota_id";
            this.lblanggota_id.Size = new System.Drawing.Size(91, 20);
            this.lblanggota_id.TabIndex = 1;
            this.lblanggota_id.Text = "ID Anggota";
            // 
            // lblbuku_id
            // 
            this.lblbuku_id.AutoSize = true;
            this.lblbuku_id.Location = new System.Drawing.Point(57, 161);
            this.lblbuku_id.Name = "lblbuku_id";
            this.lblbuku_id.Size = new System.Drawing.Size(67, 20);
            this.lblbuku_id.TabIndex = 2;
            this.lblbuku_id.Text = "ID Buku";
            // 
            // lbltglpinjam
            // 
            this.lbltglpinjam.AutoSize = true;
            this.lbltglpinjam.Location = new System.Drawing.Point(57, 193);
            this.lbltglpinjam.Name = "lbltglpinjam";
            this.lbltglpinjam.Size = new System.Drawing.Size(117, 20);
            this.lbltglpinjam.TabIndex = 3;
            this.lbltglpinjam.Text = "Tanggal Pinjam";
            // 
            // lbltglkembali
            // 
            this.lbltglkembali.AutoSize = true;
            this.lbltglkembali.Location = new System.Drawing.Point(57, 228);
            this.lbltglkembali.Name = "lbltglkembali";
            this.lbltglkembali.Size = new System.Drawing.Size(124, 20);
            this.lbltglkembali.TabIndex = 4;
            this.lbltglkembali.Text = "Tanggal kembeli";
            // 
            // txtIDPeminjaman
            // 
            this.txtIDPeminjaman.Location = new System.Drawing.Point(219, 87);
            this.txtIDPeminjaman.Name = "txtIDPeminjaman";
            this.txtIDPeminjaman.Size = new System.Drawing.Size(256, 26);
            this.txtIDPeminjaman.TabIndex = 5;
            // 
            // cmdID_anggota
            // 
            this.cmdID_anggota.FormattingEnabled = true;
            this.cmdID_anggota.Location = new System.Drawing.Point(219, 119);
            this.cmdID_anggota.Name = "cmdID_anggota";
            this.cmdID_anggota.Size = new System.Drawing.Size(256, 28);
            this.cmdID_anggota.TabIndex = 6;
            // 
            // cmdID_Buku
            // 
            this.cmdID_Buku.FormattingEnabled = true;
            this.cmdID_Buku.Location = new System.Drawing.Point(219, 153);
            this.cmdID_Buku.Name = "cmdID_Buku";
            this.cmdID_Buku.Size = new System.Drawing.Size(256, 28);
            this.cmdID_Buku.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(219, 188);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(256, 26);
            this.dateTimePicker1.TabIndex = 8;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(219, 222);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(256, 26);
            this.dateTimePicker2.TabIndex = 9;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(219, 268);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(75, 37);
            this.btnSimpan.TabIndex = 10;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(400, 268);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(75, 37);
            this.btnHapus.TabIndex = 11;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // dgvpeminjaman
            // 
            this.dgvpeminjaman.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvpeminjaman.Location = new System.Drawing.Point(576, 87);
            this.dgvpeminjaman.Name = "dgvpeminjaman";
            this.dgvpeminjaman.RowHeadersWidth = 62;
            this.dgvpeminjaman.RowTemplate.Height = 28;
            this.dgvpeminjaman.Size = new System.Drawing.Size(676, 211);
            this.dgvpeminjaman.TabIndex = 12;
            // 
            // Peminjaman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 584);
            this.Controls.Add(this.dgvpeminjaman);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.cmdID_Buku);
            this.Controls.Add(this.cmdID_anggota);
            this.Controls.Add(this.txtIDPeminjaman);
            this.Controls.Add(this.lbltglkembali);
            this.Controls.Add(this.lbltglpinjam);
            this.Controls.Add(this.lblbuku_id);
            this.Controls.Add(this.lblanggota_id);
            this.Controls.Add(this.lblID);
            this.Name = "Peminjaman";
            this.Text = "Peminjaman";
            this.Load += new System.EventHandler(this.Peminjaman_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvpeminjaman)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblanggota_id;
        private System.Windows.Forms.Label lblbuku_id;
        private System.Windows.Forms.Label lbltglpinjam;
        private System.Windows.Forms.Label lbltglkembali;
        private System.Windows.Forms.TextBox txtIDPeminjaman;
        private System.Windows.Forms.ComboBox cmdID_anggota;
        private System.Windows.Forms.ComboBox cmdID_Buku;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvpeminjaman;
    }
}