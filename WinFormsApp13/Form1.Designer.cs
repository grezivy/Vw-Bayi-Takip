namespace WinFormsApp13
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstModeller = new ListBox();
            lstDonanimlar = new ListBox();
            lblStokDurumu = new Label();
            dgvMusteriler = new DataGridView();
            txtAdSoyad = new TextBox();
            btnMusteriEkle = new Button();
            btnMusteriSil = new Button();
            txtTelefon = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // lstModeller
            // 
            lstModeller.FormattingEnabled = true;
            lstModeller.Location = new Point(44, 94);
            lstModeller.Name = "lstModeller";
            lstModeller.Size = new Size(244, 229);
            lstModeller.TabIndex = 0;
            lstModeller.SelectedIndexChanged += lstModeller_SelectedIndexChanged;
            // 
            // lstDonanimlar
            // 
            lstDonanimlar.FormattingEnabled = true;
            lstDonanimlar.Location = new Point(316, 94);
            lstDonanimlar.Name = "lstDonanimlar";
            lstDonanimlar.Size = new Size(244, 229);
            lstDonanimlar.TabIndex = 1;
            lstDonanimlar.SelectedIndexChanged += lstDonanimlar_SelectedIndexChanged;
            // 
            // lblStokDurumu
            // 
            lblStokDurumu.AutoSize = true;
            lblStokDurumu.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblStokDurumu.Location = new Point(642, 231);
            lblStokDurumu.Name = "lblStokDurumu";
            lblStokDurumu.Size = new Size(88, 47);
            lblStokDurumu.TabIndex = 2;
            lblStokDurumu.Text = "Stok";
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Location = new Point(53, 405);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Size = new Size(845, 217);
            dgvMusteriler.TabIndex = 3;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAdSoyad.Location = new Point(672, 104);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(147, 35);
            txtAdSoyad.TabIndex = 4;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.Location = new Point(847, 106);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(101, 42);
            btnMusteriEkle.TabIndex = 5;
            btnMusteriEkle.Text = "Müsteri Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = true;
            btnMusteriEkle.Click += btnMusteriEkle_Click_1;
            // 
            // btnMusteriSil
            // 
            btnMusteriSil.Location = new Point(847, 154);
            btnMusteriSil.Name = "btnMusteriSil";
            btnMusteriSil.Size = new Size(101, 41);
            btnMusteriSil.TabIndex = 6;
            btnMusteriSil.Text = "Müsteri Sil";
            btnMusteriSil.UseVisualStyleBackColor = true;
            btnMusteriSil.Click += btnMusteriSil_Click_1;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtTelefon.Location = new Point(672, 160);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(147, 35);
            txtTelefon.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(575, 111);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 8;
            label1.Text = "Ad Soyad";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(575, 167);
            label2.Name = "label2";
            label2.Size = new Size(73, 25);
            label2.TabIndex = 9;
            label2.Text = "Telefon";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(976, 653);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelefon);
            Controls.Add(btnMusteriSil);
            Controls.Add(btnMusteriEkle);
            Controls.Add(txtAdSoyad);
            Controls.Add(dgvMusteriler);
            Controls.Add(lblStokDurumu);
            Controls.Add(lstDonanimlar);
            Controls.Add(lstModeller);
            Name = "Form1";
            Text = "Vw Bayi Takip";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstModeller;
        private ListBox lstDonanimlar;
        private Label lblStokDurumu;
        private DataGridView dgvMusteriler;
        private TextBox txtAdSoyad;
        private Button btnMusteriEkle;
        private Button btnMusteriSil;
        private TextBox txtTelefon;
        private Label label1;
        private Label label2;
    }
}
