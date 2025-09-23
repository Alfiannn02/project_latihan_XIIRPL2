namespace project_latihan_XIIRPL2
{
    partial class Form1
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
            this.lblisbn = new System.Windows.Forms.Label();
            this.lbljudul = new System.Windows.Forms.Label();
            this.lblpengarang = new System.Windows.Forms.Label();
            this.lblpenerbit = new System.Windows.Forms.Label();
            this.txtisbn = new System.Windows.Forms.TextBox();
            this.txtjudul = new System.Windows.Forms.TextBox();
            this.txtpengarang = new System.Windows.Forms.TextBox();
            this.txtpenerbit = new System.Windows.Forms.TextBox();
            this.btnsimpan = new System.Windows.Forms.Button();
            this.btnhapus = new System.Windows.Forms.Button();
            this.dgvbuku = new System.Windows.Forms.DataGridView();
            this.btntutup = new System.Windows.Forms.Button();
            this.txtbuku = new System.Windows.Forms.Label();
            this.btntampilan = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvbuku)).BeginInit();
            this.SuspendLayout();
            // 
            // lblisbn
            // 
            this.lblisbn.AutoSize = true;
            this.lblisbn.Location = new System.Drawing.Point(343, 110);
            this.lblisbn.Name = "lblisbn";
            this.lblisbn.Size = new System.Drawing.Size(47, 20);
            this.lblisbn.TabIndex = 0;
            this.lblisbn.Text = "ISBN";
            // 
            // lbljudul
            // 
            this.lbljudul.AutoSize = true;
            this.lbljudul.Location = new System.Drawing.Point(343, 146);
            this.lbljudul.Name = "lbljudul";
            this.lbljudul.Size = new System.Drawing.Size(47, 20);
            this.lbljudul.TabIndex = 1;
            this.lbljudul.Text = "Judul";
            // 
            // lblpengarang
            // 
            this.lblpengarang.AutoSize = true;
            this.lblpengarang.Location = new System.Drawing.Point(303, 187);
            this.lblpengarang.Name = "lblpengarang";
            this.lblpengarang.Size = new System.Drawing.Size(87, 20);
            this.lblpengarang.TabIndex = 2;
            this.lblpengarang.Text = "Pengarang";
            // 
            // lblpenerbit
            // 
            this.lblpenerbit.AutoSize = true;
            this.lblpenerbit.Location = new System.Drawing.Point(322, 228);
            this.lblpenerbit.Name = "lblpenerbit";
            this.lblpenerbit.Size = new System.Drawing.Size(68, 20);
            this.lblpenerbit.TabIndex = 3;
            this.lblpenerbit.Text = "Penerbit";
            // 
            // txtisbn
            // 
            this.txtisbn.Location = new System.Drawing.Point(430, 104);
            this.txtisbn.Name = "txtisbn";
            this.txtisbn.Size = new System.Drawing.Size(198, 26);
            this.txtisbn.TabIndex = 4;
            this.txtisbn.TextChanged += new System.EventHandler(this.txtisbn_TextChanged);
            // 
            // txtjudul
            // 
            this.txtjudul.Location = new System.Drawing.Point(430, 143);
            this.txtjudul.Name = "txtjudul";
            this.txtjudul.Size = new System.Drawing.Size(198, 26);
            this.txtjudul.TabIndex = 5;
            // 
            // txtpengarang
            // 
            this.txtpengarang.Location = new System.Drawing.Point(430, 184);
            this.txtpengarang.Name = "txtpengarang";
            this.txtpengarang.Size = new System.Drawing.Size(198, 26);
            this.txtpengarang.TabIndex = 6;
            // 
            // txtpenerbit
            // 
            this.txtpenerbit.Location = new System.Drawing.Point(430, 225);
            this.txtpenerbit.Name = "txtpenerbit";
            this.txtpenerbit.Size = new System.Drawing.Size(198, 26);
            this.txtpenerbit.TabIndex = 7;
            // 
            // btnsimpan
            // 
            this.btnsimpan.Location = new System.Drawing.Point(305, 277);
            this.btnsimpan.Name = "btnsimpan";
            this.btnsimpan.Size = new System.Drawing.Size(75, 39);
            this.btnsimpan.TabIndex = 8;
            this.btnsimpan.Text = "Simpan";
            this.btnsimpan.UseVisualStyleBackColor = true;
            this.btnsimpan.Click += new System.EventHandler(this.btnsimpan_Click);
            // 
            // btnhapus
            // 
            this.btnhapus.Location = new System.Drawing.Point(420, 277);
            this.btnhapus.Name = "btnhapus";
            this.btnhapus.Size = new System.Drawing.Size(75, 39);
            this.btnhapus.TabIndex = 9;
            this.btnhapus.Text = "Hapus";
            this.btnhapus.UseVisualStyleBackColor = true;
            this.btnhapus.Click += new System.EventHandler(this.btnhapus_Click);
            // 
            // dgvbuku
            // 
            this.dgvbuku.BackgroundColor = System.Drawing.SystemColors.MenuHighlight;
            this.dgvbuku.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvbuku.Location = new System.Drawing.Point(307, 365);
            this.dgvbuku.Name = "dgvbuku";
            this.dgvbuku.RowHeadersWidth = 62;
            this.dgvbuku.RowTemplate.Height = 28;
            this.dgvbuku.Size = new System.Drawing.Size(616, 231);
            this.dgvbuku.TabIndex = 10;
            this.dgvbuku.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvbuku_CellClick);
            this.dgvbuku.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvbuku_CellContentClick);
            // 
            // btntutup
            // 
            this.btntutup.Location = new System.Drawing.Point(534, 277);
            this.btntutup.Name = "btntutup";
            this.btntutup.Size = new System.Drawing.Size(75, 39);
            this.btntutup.TabIndex = 11;
            this.btntutup.Text = "Tutup";
            this.btntutup.UseVisualStyleBackColor = true;
            this.btntutup.Click += new System.EventHandler(this.btntutup_Click);
            // 
            // txtbuku
            // 
            this.txtbuku.AutoSize = true;
            this.txtbuku.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.txtbuku.Location = new System.Drawing.Point(489, 43);
            this.txtbuku.Name = "txtbuku";
            this.txtbuku.Size = new System.Drawing.Size(46, 20);
            this.txtbuku.TabIndex = 12;
            this.txtbuku.Text = "Buku";
            this.txtbuku.Click += new System.EventHandler(this.txtbuku_Click);
            // 
            // btntampilan
            // 
            this.btntampilan.Location = new System.Drawing.Point(642, 277);
            this.btntampilan.Name = "btntampilan";
            this.btntampilan.Size = new System.Drawing.Size(129, 39);
            this.btntampilan.TabIndex = 13;
            this.btntampilan.Text = "Tampil Data";
            this.btntampilan.UseVisualStyleBackColor = true;
            this.btntampilan.Click += new System.EventHandler(this.btntampilan_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(794, 277);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(129, 39);
            this.btnEdit.TabIndex = 14;
            this.btnEdit.Text = "Edit Data";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1314, 628);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btntampilan);
            this.Controls.Add(this.txtbuku);
            this.Controls.Add(this.btntutup);
            this.Controls.Add(this.dgvbuku);
            this.Controls.Add(this.btnhapus);
            this.Controls.Add(this.btnsimpan);
            this.Controls.Add(this.txtpenerbit);
            this.Controls.Add(this.txtpengarang);
            this.Controls.Add(this.txtjudul);
            this.Controls.Add(this.txtisbn);
            this.Controls.Add(this.lblpenerbit);
            this.Controls.Add(this.lblpengarang);
            this.Controls.Add(this.lbljudul);
            this.Controls.Add(this.lblisbn);
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvbuku)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblisbn;
        private System.Windows.Forms.Label lbljudul;
        private System.Windows.Forms.Label lblpengarang;
        private System.Windows.Forms.Label lblpenerbit;
        private System.Windows.Forms.TextBox txtisbn;
        private System.Windows.Forms.TextBox txtjudul;
        private System.Windows.Forms.TextBox txtpengarang;
        private System.Windows.Forms.TextBox txtpenerbit;
        private System.Windows.Forms.Button btnsimpan;
        private System.Windows.Forms.Button btnhapus;
        private System.Windows.Forms.DataGridView dgvbuku;
        private System.Windows.Forms.Button btntutup;
        private System.Windows.Forms.Label txtbuku;
        private System.Windows.Forms.Button btntampilan;
        private System.Windows.Forms.Button btnEdit;
    }
}

