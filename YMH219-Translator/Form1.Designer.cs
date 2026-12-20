namespace YMH219_Translator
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
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            btnCevir = new Button();
            txtKaynak = new TextBox();
            txtSonuc = new TextBox();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblKaynak
            // 
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(15, 19);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(80, 20);
            lblKaynak.TabIndex = 0;
            lblKaynak.Text = "Kaynak dil:";
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(101, 13);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(130, 28);
            cmbKaynak.TabIndex = 1;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(234, 13);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(40, 27);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // lblHedef
            // 
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(280, 19);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(74, 20);
            lblHedef.TabIndex = 3;
            lblHedef.Text = "Hedef dil:";
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(360, 16);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(130, 28);
            cmbHedef.TabIndex = 4;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(495, 13);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(90, 27);
            btnCevir.TabIndex = 5;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // txtKaynak
            // 
            txtKaynak.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynak.Location = new Point(15, 55);
            txtKaynak.MaxLength = 500;
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(654, 170);
            txtKaynak.TabIndex = 6;
            // 
            // txtSonuc
            // 
            txtSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSonuc.Location = new Point(15, 240);
            txtSonuc.MaxLength = 500;
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(654, 170);
            txtSonuc.TabIndex = 7;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(15, 430);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 473);
            Controls.Add(lblDurum);
            Controls.Add(txtSonuc);
            Controls.Add(txtKaynak);
            Controls.Add(btnCevir);
            Controls.Add(cmbHedef);
            Controls.Add(lblHedef);
            Controls.Add(btnDegistir);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            MinimumSize = new Size(560, 420);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Çeviri Uygulaması";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private Button btnCevir;
        private TextBox txtKaynak;
        private TextBox txtSonuc;
        private Label lblDurum;
    }
}
