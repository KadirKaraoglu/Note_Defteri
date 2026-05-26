namespace Not_defteri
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
            this.components = new System.ComponentModel.Container();
            this.jsonDataSource1 = new DevExpress.DataAccess.Json.JsonDataSource(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbKonuSec = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.rtbIcerik = new System.Windows.Forms.RichTextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lbNotlar = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();
            this.btnFitrele = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // jsonDataSource1
            // 
            this.jsonDataSource1.Name = "jsonDataSource1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Title :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtBaslik
            // 
            this.txtBaslik.Location = new System.Drawing.Point(184, 34);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(334, 38);
            this.txtBaslik.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Topic :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cmbKonuSec
            // 
            this.cmbKonuSec.FormattingEnabled = true;
            this.cmbKonuSec.Location = new System.Drawing.Point(184, 116);
            this.cmbKonuSec.Name = "cmbKonuSec";
            this.cmbKonuSec.Size = new System.Drawing.Size(334, 39);
            this.cmbKonuSec.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 32);
            this.label3.TabIndex = 4;
            this.label3.Text = "Not : ";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // rtbIcerik
            // 
            this.rtbIcerik.Location = new System.Drawing.Point(55, 208);
            this.rtbIcerik.Name = "rtbIcerik";
            this.rtbIcerik.Size = new System.Drawing.Size(845, 407);
            this.rtbIcerik.TabIndex = 5;
            this.rtbIcerik.Text = "";
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnKaydet.Location = new System.Drawing.Point(763, 621);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(137, 42);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Save";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lbNotlar
            // 
            this.lbNotlar.FormattingEnabled = true;
            this.lbNotlar.ItemHeight = 31;
            this.lbNotlar.Location = new System.Drawing.Point(920, 208);
            this.lbNotlar.Name = "lbNotlar";
            this.lbNotlar.Size = new System.Drawing.Size(318, 407);
            this.lbNotlar.TabIndex = 7;
            this.lbNotlar.SelectedIndexChanged += new System.EventHandler(this.lbNotlar_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(914, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 32);
            this.label4.TabIndex = 8;
            this.label4.Text = "Choice";
            // 
            // cmbFiltre
            // 
            this.cmbFiltre.FormattingEnabled = true;
            this.cmbFiltre.Location = new System.Drawing.Point(1012, 30);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(226, 39);
            this.cmbFiltre.TabIndex = 9;
            // 
            // btnFitrele
            // 
            this.btnFitrele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnFitrele.Location = new System.Drawing.Point(920, 82);
            this.btnFitrele.Name = "btnFitrele";
            this.btnFitrele.Size = new System.Drawing.Size(318, 42);
            this.btnFitrele.TabIndex = 10;
            this.btnFitrele.Text = "Filter";
            this.btnFitrele.UseVisualStyleBackColor = false;
            this.btnFitrele.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.Lime;
            this.btnTemizle.Location = new System.Drawing.Point(918, 143);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(318, 42);
            this.btnTemizle.TabIndex = 11;
            this.btnTemizle.Text = "Clear";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1250, 685);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnFitrele);
            this.Controls.Add(this.cmbFiltre);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbNotlar);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.rtbIcerik);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbKonuSec);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.DataAccess.Json.JsonDataSource jsonDataSource1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbKonuSec;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ListBox lbNotlar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbFiltre;
        private System.Windows.Forms.Button btnFitrele;
        private System.Windows.Forms.Button btnTemizle;
    }
}

