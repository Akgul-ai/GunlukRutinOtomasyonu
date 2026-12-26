namespace GunlukRutinOtomasyonu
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
            this.textBaslik = new DevExpress.XtraEditors.TextEdit();
            this.cmbKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            this.timeHedef = new DevExpress.XtraEditors.TimeEdit();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.gridAliskanliklar = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnTamamla = new DevExpress.XtraEditors.SimpleButton();
            this.xtraScrollableControl1 = new DevExpress.XtraEditors.XtraScrollableControl();
            this.btnGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnAiOneri = new DevExpress.XtraEditors.SimpleButton();
            this.memoAiSonuc = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textBaslik.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeHedef.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAliskanliklar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.xtraScrollableControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoAiSonuc.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textBaslik
            // 
            this.textBaslik.Location = new System.Drawing.Point(22, 13);
            this.textBaslik.Margin = new System.Windows.Forms.Padding(4);
            this.textBaslik.Name = "textBaslik";
            this.textBaslik.Size = new System.Drawing.Size(117, 22);
            this.textBaslik.TabIndex = 0;
            // 
            // cmbKategori
            // 
            this.cmbKategori.Location = new System.Drawing.Point(156, 13);
            this.cmbKategori.Margin = new System.Windows.Forms.Padding(4);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbKategori.Size = new System.Drawing.Size(117, 22);
            this.cmbKategori.TabIndex = 1;
            // 
            // timeHedef
            // 
            this.timeHedef.EditValue = new System.DateTime(2026, 12, 9, 0, 0, 0, 0);
            this.timeHedef.Location = new System.Drawing.Point(281, 13);
            this.timeHedef.Margin = new System.Windows.Forms.Padding(4);
            this.timeHedef.Name = "timeHedef";
            this.timeHedef.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.timeHedef.Size = new System.Drawing.Size(116, 24);
            this.timeHedef.TabIndex = 2;
            // 
            // btnEkle
            // 
            this.btnEkle.Appearance.BackColor = System.Drawing.Color.SeaGreen;
            this.btnEkle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Appearance.Options.UseBackColor = true;
            this.btnEkle.Appearance.Options.UseForeColor = true;
            this.btnEkle.Location = new System.Drawing.Point(417, 1);
            this.btnEkle.Margin = new System.Windows.Forms.Padding(4);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(88, 45);
            this.btnEkle.TabIndex = 3;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // gridAliskanliklar
            // 
            this.gridAliskanliklar.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.gridAliskanliklar.Location = new System.Drawing.Point(37, 57);
            this.gridAliskanliklar.MainView = this.gridView1;
            this.gridAliskanliklar.Margin = new System.Windows.Forms.Padding(4);
            this.gridAliskanliklar.Name = "gridAliskanliklar";
            this.gridAliskanliklar.Size = new System.Drawing.Size(528, 540);
            this.gridAliskanliklar.TabIndex = 4;
            this.gridAliskanliklar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.DetailHeight = 431;
            this.gridView1.GridControl = this.gridAliskanliklar;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsEditForm.PopupEditFormWidth = 933;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // btnTamamla
            // 
            this.btnTamamla.Location = new System.Drawing.Point(124, 663);
            this.btnTamamla.Margin = new System.Windows.Forms.Padding(4);
            this.btnTamamla.Name = "btnTamamla";
            this.btnTamamla.Size = new System.Drawing.Size(154, 48);
            this.btnTamamla.TabIndex = 5;
            this.btnTamamla.Text = "Tamamlandı İşaretle";
            this.btnTamamla.Click += new System.EventHandler(this.btnTamamla_Click);
            // 
            // xtraScrollableControl1
            // 
            this.xtraScrollableControl1.Controls.Add(this.btnGuncelle);
            this.xtraScrollableControl1.Location = new System.Drawing.Point(617, 102);
            this.xtraScrollableControl1.Name = "xtraScrollableControl1";
            this.xtraScrollableControl1.Size = new System.Drawing.Size(114, 65);
            this.xtraScrollableControl1.TabIndex = 6;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(-14, -21);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(128, 50);
            this.btnGuncelle.TabIndex = 0;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(603, 137);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(128, 47);
            this.btnSil.TabIndex = 1;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnAiOneri
            // 
            this.btnAiOneri.Location = new System.Drawing.Point(603, 190);
            this.btnAiOneri.Name = "btnAiOneri";
            this.btnAiOneri.Size = new System.Drawing.Size(128, 51);
            this.btnAiOneri.TabIndex = 2;
            this.btnAiOneri.Text = "AI Rutin Analizi";
            this.btnAiOneri.Click += new System.EventHandler(this.btnAiOneri_Click);
            // 
            // memoAiSonuc
            // 
            this.memoAiSonuc.Location = new System.Drawing.Point(782, 114);
            this.memoAiSonuc.Name = "memoAiSonuc";
            this.memoAiSonuc.Size = new System.Drawing.Size(360, 239);
            this.memoAiSonuc.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1198, 763);
            this.Controls.Add(this.memoAiSonuc);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnAiOneri);
            this.Controls.Add(this.xtraScrollableControl1);
            this.Controls.Add(this.btnTamamla);
            this.Controls.Add(this.gridAliskanliklar);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.timeHedef);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.textBaslik);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Günlük Rutin ve Alışkanlık Takibi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textBaslik.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.timeHedef.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridAliskanliklar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.xtraScrollableControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoAiSonuc.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textBaslik;
        private DevExpress.XtraEditors.ComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.TimeEdit timeHedef;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraGrid.GridControl gridAliskanliklar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnTamamla;
        private DevExpress.XtraEditors.XtraScrollableControl xtraScrollableControl1;
        private DevExpress.XtraEditors.SimpleButton btnGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnAiOneri;
        private DevExpress.XtraEditors.MemoEdit memoAiSonuc;
    }
}

