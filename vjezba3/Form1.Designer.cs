namespace vjezba3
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
            this.label1 = new System.Windows.Forms.Label();
            this.gbProizvodi = new System.Windows.Forms.GroupBox();
            this.rbDesktop = new System.Windows.Forms.RadioButton();
            this.rbLaptop = new System.Windows.Forms.RadioButton();
            this.rbMobilni = new System.Windows.Forms.RadioButton();
            this.rbGps = new System.Windows.Forms.RadioButton();
            this.lblProizvodjac = new System.Windows.Forms.Label();
            this.cbProizvodjac = new System.Windows.Forms.ComboBox();
            this.lblMemorija = new System.Windows.Forms.Label();
            this.lblProcesor = new System.Windows.Forms.Label();
            this.cbMemorija = new System.Windows.Forms.ComboBox();
            this.cbProcesor = new System.Windows.Forms.ComboBox();
            this.pbSlika = new System.Windows.Forms.PictureBox();
            this.cbPlacanje = new System.Windows.Forms.CheckBox();
            this.gbPlacanje = new System.Windows.Forms.GroupBox();
            this.cbEuro = new System.Windows.Forms.CheckBox();
            this.cbKuna = new System.Windows.Forms.CheckBox();
            this.lblPlacanjeKaticom = new System.Windows.Forms.Label();
            this.lbKartice = new System.Windows.Forms.ListBox();
            this.gbOsobniPodaci = new System.Windows.Forms.GroupBox();
            this.lblImePrezime = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblAdresa = new System.Windows.Forms.Label();
            this.txtImePrezime = new System.Windows.Forms.TextBox();
            this.txtAdresa = new System.Windows.Forms.TextBox();
            this.mtbZiroRacun = new System.Windows.Forms.MaskedTextBox();
            this.mKalendar = new System.Windows.Forms.MonthCalendar();
            this.btnIzlaz = new System.Windows.Forms.Button();
            this.btnPotvrdi = new System.Windows.Forms.Button();
            this.gbProizvodi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).BeginInit();
            this.gbPlacanje.SuspendLayout();
            this.gbOsobniPodaci.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(137, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(310, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Online kupovine - najbolja ponuda";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gbProizvodi
            // 
            this.gbProizvodi.Controls.Add(this.rbGps);
            this.gbProizvodi.Controls.Add(this.rbMobilni);
            this.gbProizvodi.Controls.Add(this.rbLaptop);
            this.gbProizvodi.Controls.Add(this.rbDesktop);
            this.gbProizvodi.Location = new System.Drawing.Point(12, 54);
            this.gbProizvodi.Name = "gbProizvodi";
            this.gbProizvodi.Size = new System.Drawing.Size(125, 126);
            this.gbProizvodi.TabIndex = 1;
            this.gbProizvodi.TabStop = false;
            this.gbProizvodi.Text = "Proizvodi";
            // 
            // rbDesktop
            // 
            this.rbDesktop.AutoSize = true;
            this.rbDesktop.Location = new System.Drawing.Point(6, 19);
            this.rbDesktop.Name = "rbDesktop";
            this.rbDesktop.Size = new System.Drawing.Size(109, 17);
            this.rbDesktop.TabIndex = 0;
            this.rbDesktop.TabStop = true;
            this.rbDesktop.Text = "Desktop računalo";
            this.rbDesktop.UseVisualStyleBackColor = true;
            // 
            // rbLaptop
            // 
            this.rbLaptop.AutoSize = true;
            this.rbLaptop.Location = new System.Drawing.Point(6, 42);
            this.rbLaptop.Name = "rbLaptop";
            this.rbLaptop.Size = new System.Drawing.Size(102, 17);
            this.rbLaptop.TabIndex = 1;
            this.rbLaptop.TabStop = true;
            this.rbLaptop.Text = "Laptop računalo";
            this.rbLaptop.UseVisualStyleBackColor = true;
            // 
            // rbMobilni
            // 
            this.rbMobilni.AutoSize = true;
            this.rbMobilni.Location = new System.Drawing.Point(6, 65);
            this.rbMobilni.Name = "rbMobilni";
            this.rbMobilni.Size = new System.Drawing.Size(93, 17);
            this.rbMobilni.TabIndex = 2;
            this.rbMobilni.TabStop = true;
            this.rbMobilni.Text = "Mobilni telefon";
            this.rbMobilni.UseVisualStyleBackColor = true;
            // 
            // rbGps
            // 
            this.rbGps.AutoSize = true;
            this.rbGps.Location = new System.Drawing.Point(6, 88);
            this.rbGps.Name = "rbGps";
            this.rbGps.Size = new System.Drawing.Size(80, 17);
            this.rbGps.TabIndex = 3;
            this.rbGps.TabStop = true;
            this.rbGps.Text = "GPS uređaj";
            this.rbGps.UseVisualStyleBackColor = true;
            // 
            // lblProizvodjac
            // 
            this.lblProizvodjac.AutoSize = true;
            this.lblProizvodjac.Location = new System.Drawing.Point(158, 54);
            this.lblProizvodjac.Name = "lblProizvodjac";
            this.lblProizvodjac.Size = new System.Drawing.Size(61, 13);
            this.lblProizvodjac.TabIndex = 2;
            this.lblProizvodjac.Text = "Proizvođač";
            this.lblProizvodjac.Visible = false;
            // 
            // cbProizvodjac
            // 
            this.cbProizvodjac.FormattingEnabled = true;
            this.cbProizvodjac.Location = new System.Drawing.Point(161, 71);
            this.cbProizvodjac.Name = "cbProizvodjac";
            this.cbProizvodjac.Size = new System.Drawing.Size(171, 21);
            this.cbProizvodjac.TabIndex = 3;
            this.cbProizvodjac.Visible = false;
            // 
            // lblMemorija
            // 
            this.lblMemorija.AutoSize = true;
            this.lblMemorija.Location = new System.Drawing.Point(158, 142);
            this.lblMemorija.Name = "lblMemorija";
            this.lblMemorija.Size = new System.Drawing.Size(49, 13);
            this.lblMemorija.TabIndex = 4;
            this.lblMemorija.Text = "Memorija";
            this.lblMemorija.Visible = false;
            // 
            // lblProcesor
            // 
            this.lblProcesor.AutoSize = true;
            this.lblProcesor.Location = new System.Drawing.Point(158, 98);
            this.lblProcesor.Name = "lblProcesor";
            this.lblProcesor.Size = new System.Drawing.Size(49, 13);
            this.lblProcesor.TabIndex = 5;
            this.lblProcesor.Text = "Procesor";
            this.lblProcesor.Visible = false;
            this.lblProcesor.Click += new System.EventHandler(this.label3_Click);
            // 
            // cbMemorija
            // 
            this.cbMemorija.FormattingEnabled = true;
            this.cbMemorija.Location = new System.Drawing.Point(161, 159);
            this.cbMemorija.Name = "cbMemorija";
            this.cbMemorija.Size = new System.Drawing.Size(171, 21);
            this.cbMemorija.TabIndex = 6;
            this.cbMemorija.Visible = false;
            // 
            // cbProcesor
            // 
            this.cbProcesor.FormattingEnabled = true;
            this.cbProcesor.Location = new System.Drawing.Point(161, 119);
            this.cbProcesor.Name = "cbProcesor";
            this.cbProcesor.Size = new System.Drawing.Size(171, 21);
            this.cbProcesor.TabIndex = 7;
            this.cbProcesor.Visible = false;
            // 
            // pbSlika
            // 
            this.pbSlika.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbSlika.Location = new System.Drawing.Point(361, 54);
            this.pbSlika.Name = "pbSlika";
            this.pbSlika.Size = new System.Drawing.Size(225, 202);
            this.pbSlika.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSlika.TabIndex = 8;
            this.pbSlika.TabStop = false;
            // 
            // cbPlacanje
            // 
            this.cbPlacanje.AutoSize = true;
            this.cbPlacanje.Location = new System.Drawing.Point(12, 186);
            this.cbPlacanje.Name = "cbPlacanje";
            this.cbPlacanje.Size = new System.Drawing.Size(67, 17);
            this.cbPlacanje.TabIndex = 9;
            this.cbPlacanje.Text = "Plaćanje";
            this.cbPlacanje.UseVisualStyleBackColor = true;
            // 
            // gbPlacanje
            // 
            this.gbPlacanje.Controls.Add(this.gbOsobniPodaci);
            this.gbPlacanje.Controls.Add(this.lbKartice);
            this.gbPlacanje.Controls.Add(this.lblPlacanjeKaticom);
            this.gbPlacanje.Controls.Add(this.cbKuna);
            this.gbPlacanje.Controls.Add(this.cbEuro);
            this.gbPlacanje.Location = new System.Drawing.Point(12, 209);
            this.gbPlacanje.Name = "gbPlacanje";
            this.gbPlacanje.Size = new System.Drawing.Size(322, 187);
            this.gbPlacanje.TabIndex = 10;
            this.gbPlacanje.TabStop = false;
            this.gbPlacanje.Text = "PLacanje";
            this.gbPlacanje.Visible = false;
            // 
            // cbEuro
            // 
            this.cbEuro.AutoSize = true;
            this.cbEuro.Location = new System.Drawing.Point(63, 19);
            this.cbEuro.Name = "cbEuro";
            this.cbEuro.Size = new System.Drawing.Size(48, 17);
            this.cbEuro.TabIndex = 0;
            this.cbEuro.Text = "Euro";
            this.cbEuro.UseVisualStyleBackColor = true;
            this.cbEuro.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cbKuna
            // 
            this.cbKuna.AutoSize = true;
            this.cbKuna.Location = new System.Drawing.Point(6, 19);
            this.cbKuna.Name = "cbKuna";
            this.cbKuna.Size = new System.Drawing.Size(51, 17);
            this.cbKuna.TabIndex = 1;
            this.cbKuna.Text = "Kuna";
            this.cbKuna.UseVisualStyleBackColor = true;
            // 
            // lblPlacanjeKaticom
            // 
            this.lblPlacanjeKaticom.AutoSize = true;
            this.lblPlacanjeKaticom.Location = new System.Drawing.Point(3, 48);
            this.lblPlacanjeKaticom.Name = "lblPlacanjeKaticom";
            this.lblPlacanjeKaticom.Size = new System.Drawing.Size(91, 13);
            this.lblPlacanjeKaticom.TabIndex = 2;
            this.lblPlacanjeKaticom.Text = "Plaćanje karticom";
            this.lblPlacanjeKaticom.Click += new System.EventHandler(this.lblPlacanjeKaticom_Click);
            // 
            // lbKartice
            // 
            this.lbKartice.FormattingEnabled = true;
            this.lbKartice.Location = new System.Drawing.Point(6, 64);
            this.lbKartice.Name = "lbKartice";
            this.lbKartice.Size = new System.Drawing.Size(105, 108);
            this.lbKartice.TabIndex = 3;
            // 
            // gbOsobniPodaci
            // 
            this.gbOsobniPodaci.Controls.Add(this.mtbZiroRacun);
            this.gbOsobniPodaci.Controls.Add(this.txtAdresa);
            this.gbOsobniPodaci.Controls.Add(this.txtImePrezime);
            this.gbOsobniPodaci.Controls.Add(this.lblAdresa);
            this.gbOsobniPodaci.Controls.Add(this.label2);
            this.gbOsobniPodaci.Controls.Add(this.lblImePrezime);
            this.gbOsobniPodaci.Location = new System.Drawing.Point(117, 19);
            this.gbOsobniPodaci.Name = "gbOsobniPodaci";
            this.gbOsobniPodaci.Size = new System.Drawing.Size(192, 156);
            this.gbOsobniPodaci.TabIndex = 4;
            this.gbOsobniPodaci.TabStop = false;
            this.gbOsobniPodaci.Text = "Osobni podaci";
            this.gbOsobniPodaci.Enter += new System.EventHandler(this.gbOsobniPodaci_Enter);
            // 
            // lblImePrezime
            // 
            this.lblImePrezime.AutoSize = true;
            this.lblImePrezime.Location = new System.Drawing.Point(6, 16);
            this.lblImePrezime.Name = "lblImePrezime";
            this.lblImePrezime.Size = new System.Drawing.Size(68, 13);
            this.lblImePrezime.TabIndex = 3;
            this.lblImePrezime.Text = "Ime i prezime";
            this.lblImePrezime.Click += new System.EventHandler(this.lblImePrezime_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Žiro-račun";
            // 
            // lblAdresa
            // 
            this.lblAdresa.AutoSize = true;
            this.lblAdresa.Location = new System.Drawing.Point(9, 55);
            this.lblAdresa.Name = "lblAdresa";
            this.lblAdresa.Size = new System.Drawing.Size(40, 13);
            this.lblAdresa.TabIndex = 5;
            this.lblAdresa.Text = "Adresa";
            this.lblAdresa.Click += new System.EventHandler(this.txtAdresa_Click);
            // 
            // txtImePrezime
            // 
            this.txtImePrezime.Location = new System.Drawing.Point(7, 32);
            this.txtImePrezime.Name = "txtImePrezime";
            this.txtImePrezime.Size = new System.Drawing.Size(179, 20);
            this.txtImePrezime.TabIndex = 6;
            // 
            // txtAdresa
            // 
            this.txtAdresa.Location = new System.Drawing.Point(6, 71);
            this.txtAdresa.Name = "txtAdresa";
            this.txtAdresa.Size = new System.Drawing.Size(179, 20);
            this.txtAdresa.TabIndex = 8;
            // 
            // mtbZiroRacun
            // 
            this.mtbZiroRacun.Location = new System.Drawing.Point(9, 111);
            this.mtbZiroRacun.Name = "mtbZiroRacun";
            this.mtbZiroRacun.Size = new System.Drawing.Size(179, 20);
            this.mtbZiroRacun.TabIndex = 9;
            // 
            // mKalendar
            // 
            this.mKalendar.Location = new System.Drawing.Point(361, 257);
            this.mKalendar.Name = "mKalendar";
            this.mKalendar.TabIndex = 11;
            // 
            // btnIzlaz
            // 
            this.btnIzlaz.Location = new System.Drawing.Point(12, 402);
            this.btnIzlaz.Name = "btnIzlaz";
            this.btnIzlaz.Size = new System.Drawing.Size(75, 23);
            this.btnIzlaz.TabIndex = 12;
            this.btnIzlaz.Text = "Izlaz";
            this.btnIzlaz.UseVisualStyleBackColor = true;
            // 
            // btnPotvrdi
            // 
            this.btnPotvrdi.Location = new System.Drawing.Point(257, 402);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size = new System.Drawing.Size(75, 23);
            this.btnPotvrdi.TabIndex = 13;
            this.btnPotvrdi.Text = "Potvrdi";
            this.btnPotvrdi.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 429);
            this.Controls.Add(this.btnPotvrdi);
            this.Controls.Add(this.btnIzlaz);
            this.Controls.Add(this.mKalendar);
            this.Controls.Add(this.gbPlacanje);
            this.Controls.Add(this.cbPlacanje);
            this.Controls.Add(this.pbSlika);
            this.Controls.Add(this.cbProcesor);
            this.Controls.Add(this.cbMemorija);
            this.Controls.Add(this.lblProcesor);
            this.Controls.Add(this.lblMemorija);
            this.Controls.Add(this.cbProizvodjac);
            this.Controls.Add(this.lblProizvodjac);
            this.Controls.Add(this.gbProizvodi);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Online kupovine";
            this.gbProizvodi.ResumeLayout(false);
            this.gbProizvodi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSlika)).EndInit();
            this.gbPlacanje.ResumeLayout(false);
            this.gbPlacanje.PerformLayout();
            this.gbOsobniPodaci.ResumeLayout(false);
            this.gbOsobniPodaci.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbProizvodi;
        private System.Windows.Forms.RadioButton rbGps;
        private System.Windows.Forms.RadioButton rbMobilni;
        private System.Windows.Forms.RadioButton rbLaptop;
        private System.Windows.Forms.RadioButton rbDesktop;
        private System.Windows.Forms.Label lblProizvodjac;
        private System.Windows.Forms.ComboBox cbProizvodjac;
        private System.Windows.Forms.Label lblMemorija;
        private System.Windows.Forms.Label lblProcesor;
        private System.Windows.Forms.ComboBox cbMemorija;
        private System.Windows.Forms.ComboBox cbProcesor;
        private System.Windows.Forms.PictureBox pbSlika;
        private System.Windows.Forms.CheckBox cbPlacanje;
        private System.Windows.Forms.GroupBox gbPlacanje;
        private System.Windows.Forms.CheckBox cbKuna;
        private System.Windows.Forms.CheckBox cbEuro;
        private System.Windows.Forms.Label lblPlacanjeKaticom;
        private System.Windows.Forms.GroupBox gbOsobniPodaci;
        private System.Windows.Forms.TextBox txtAdresa;
        private System.Windows.Forms.TextBox txtImePrezime;
        private System.Windows.Forms.Label lblAdresa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblImePrezime;
        private System.Windows.Forms.ListBox lbKartice;
        private System.Windows.Forms.MaskedTextBox mtbZiroRacun;
        private System.Windows.Forms.MonthCalendar mKalendar;
        private System.Windows.Forms.Button btnIzlaz;
        private System.Windows.Forms.Button btnPotvrdi;
    }
}