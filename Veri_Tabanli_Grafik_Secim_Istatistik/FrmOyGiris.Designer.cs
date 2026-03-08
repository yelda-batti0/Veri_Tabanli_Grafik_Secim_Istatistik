namespace Veri_Tabanli_Grafik_Secim_Istatistik
{
    partial class FrmOyGiris
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtaprt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtbprt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtcprt = new System.Windows.Forms.TextBox();
            this.txtdprt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txteprt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnoy = new System.Windows.Forms.Button();
            this.btncikis = new System.Windows.Forms.Button();
            this.btngrfk = new System.Windows.Forms.Button();
            this.txtilcead = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(90, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "İLÇE ADI:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(99, 216);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 45);
            this.label2.TabIndex = 1;
            this.label2.Text = "A PARTİ:";
            // 
            // txtaprt
            // 
            this.txtaprt.Location = new System.Drawing.Point(247, 213);
            this.txtaprt.Name = "txtaprt";
            this.txtaprt.Size = new System.Drawing.Size(480, 50);
            this.txtaprt.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(99, 283);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 45);
            this.label3.TabIndex = 4;
            this.label3.Text = "B PARTİ:";
            // 
            // txtbprt
            // 
            this.txtbprt.Location = new System.Drawing.Point(247, 281);
            this.txtbprt.Name = "txtbprt";
            this.txtbprt.Size = new System.Drawing.Size(480, 50);
            this.txtbprt.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(99, 350);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 45);
            this.label4.TabIndex = 6;
            this.label4.Text = "C PARTİ:";
            // 
            // txtcprt
            // 
            this.txtcprt.Location = new System.Drawing.Point(247, 349);
            this.txtcprt.Name = "txtcprt";
            this.txtcprt.Size = new System.Drawing.Size(480, 50);
            this.txtcprt.TabIndex = 4;
            // 
            // txtdprt
            // 
            this.txtdprt.Location = new System.Drawing.Point(247, 417);
            this.txtdprt.Name = "txtdprt";
            this.txtdprt.Size = new System.Drawing.Size(480, 50);
            this.txtdprt.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(99, 417);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 45);
            this.label5.TabIndex = 10;
            this.label5.Text = "D PARTİ:";
            // 
            // txteprt
            // 
            this.txteprt.Location = new System.Drawing.Point(247, 485);
            this.txteprt.Name = "txteprt";
            this.txteprt.Size = new System.Drawing.Size(480, 50);
            this.txteprt.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(99, 484);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 45);
            this.label6.TabIndex = 12;
            this.label6.Text = "E PARTİ:";
            // 
            // btnoy
            // 
            this.btnoy.Location = new System.Drawing.Point(247, 552);
            this.btnoy.Name = "btnoy";
            this.btnoy.Size = new System.Drawing.Size(480, 71);
            this.btnoy.TabIndex = 7;
            this.btnoy.Text = "Oy Girişi Yap";
            this.btnoy.UseVisualStyleBackColor = true;
            this.btnoy.Click += new System.EventHandler(this.btnoy_Click);
            // 
            // btncikis
            // 
            this.btncikis.Location = new System.Drawing.Point(507, 639);
            this.btncikis.Name = "btncikis";
            this.btncikis.Size = new System.Drawing.Size(220, 66);
            this.btncikis.TabIndex = 9;
            this.btncikis.Text = "Çıkış Yap";
            this.btncikis.UseVisualStyleBackColor = true;
            this.btncikis.Click += new System.EventHandler(this.btncikis_Click);
            // 
            // btngrfk
            // 
            this.btngrfk.Location = new System.Drawing.Point(247, 639);
            this.btngrfk.Name = "btngrfk";
            this.btngrfk.Size = new System.Drawing.Size(221, 66);
            this.btngrfk.TabIndex = 8;
            this.btngrfk.Text = "Grafikler";
            this.btngrfk.UseVisualStyleBackColor = true;
            this.btngrfk.Click += new System.EventHandler(this.btngrfk_Click);
            // 
            // txtilcead
            // 
            this.txtilcead.Location = new System.Drawing.Point(247, 73);
            this.txtilcead.Name = "txtilcead";
            this.txtilcead.Size = new System.Drawing.Size(480, 50);
            this.txtilcead.TabIndex = 1;
            // 
            // FrmOyGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.ClientSize = new System.Drawing.Size(817, 810);
            this.Controls.Add(this.txtilcead);
            this.Controls.Add(this.btngrfk);
            this.Controls.Add(this.btncikis);
            this.Controls.Add(this.btnoy);
            this.Controls.Add(this.txteprt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtdprt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtcprt);
            this.Controls.Add(this.txtbprt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtaprt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmOyGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VTGS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtaprt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtbprt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtcprt;
        private System.Windows.Forms.TextBox txtdprt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txteprt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnoy;
        private System.Windows.Forms.Button btncikis;
        private System.Windows.Forms.Button btngrfk;
        private System.Windows.Forms.TextBox txtilcead;
    }
}

