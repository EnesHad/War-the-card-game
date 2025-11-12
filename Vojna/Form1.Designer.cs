namespace Vojna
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
            pbIgralecStranskiKup = new PictureBox();
            pbIgralec = new PictureBox();
            pbRacunalnikStranskiKup = new PictureBox();
            pbRacunalnik = new PictureBox();
            btnNovaIgra = new Button();
            btnIgraj = new Button();
            lblSteviloIgralec = new Label();
            lblSteviloRacunalnik = new Label();
            lstLog = new ListBox();
            lblIgralecStranski = new Label();
            lblRacunalnikStranski = new Label();
            btnResetGame = new Button();
            btnPravila = new Button();
            ((System.ComponentModel.ISupportInitialize)pbIgralecStranskiKup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbIgralec).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbRacunalnikStranskiKup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbRacunalnik).BeginInit();
            SuspendLayout();
            // 
            // pbIgralecStranskiKup
            // 
            pbIgralecStranskiKup.Location = new Point(80, 321);
            pbIgralecStranskiKup.Name = "pbIgralecStranskiKup";
            pbIgralecStranskiKup.Size = new Size(105, 160);
            pbIgralecStranskiKup.SizeMode = PictureBoxSizeMode.StretchImage;
            pbIgralecStranskiKup.TabIndex = 1;
            pbIgralecStranskiKup.TabStop = false;
            // 
            // pbIgralec
            // 
            pbIgralec.Location = new Point(239, 321);
            pbIgralec.Name = "pbIgralec";
            pbIgralec.Size = new Size(105, 160);
            pbIgralec.SizeMode = PictureBoxSizeMode.StretchImage;
            pbIgralec.TabIndex = 2;
            pbIgralec.TabStop = false;
            // 
            // pbRacunalnikStranskiKup
            // 
            pbRacunalnikStranskiKup.Location = new Point(80, 73);
            pbRacunalnikStranskiKup.Name = "pbRacunalnikStranskiKup";
            pbRacunalnikStranskiKup.Size = new Size(105, 160);
            pbRacunalnikStranskiKup.SizeMode = PictureBoxSizeMode.StretchImage;
            pbRacunalnikStranskiKup.TabIndex = 4;
            pbRacunalnikStranskiKup.TabStop = false;
            // 
            // pbRacunalnik
            // 
            pbRacunalnik.Location = new Point(239, 73);
            pbRacunalnik.Name = "pbRacunalnik";
            pbRacunalnik.Size = new Size(105, 160);
            pbRacunalnik.SizeMode = PictureBoxSizeMode.StretchImage;
            pbRacunalnik.TabIndex = 3;
            pbRacunalnik.TabStop = false;
            // 
            // btnNovaIgra
            // 
            btnNovaIgra.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            btnNovaIgra.Location = new Point(156, 259);
            btnNovaIgra.Name = "btnNovaIgra";
            btnNovaIgra.Size = new Size(105, 46);
            btnNovaIgra.TabIndex = 6;
            btnNovaIgra.Text = "ZAČNI IGRO";
            btnNovaIgra.UseVisualStyleBackColor = true;
            btnNovaIgra.Click += btnNovaIgra_Click;
            // 
            // btnIgraj
            // 
            btnIgraj.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            btnIgraj.Location = new Point(239, 259);
            btnIgraj.Name = "btnIgraj";
            btnIgraj.Size = new Size(105, 46);
            btnIgraj.TabIndex = 7;
            btnIgraj.Text = "POKAŽI KARTO";
            btnIgraj.UseVisualStyleBackColor = true;
            btnIgraj.Click += btnIgraj_Click;
            // 
            // lblSteviloIgralec
            // 
            lblSteviloIgralec.AutoSize = true;
            lblSteviloIgralec.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold);
            lblSteviloIgralec.Location = new Point(268, 484);
            lblSteviloIgralec.Name = "lblSteviloIgralec";
            lblSteviloIgralec.Size = new Size(58, 31);
            lblSteviloIgralec.TabIndex = 10;
            lblSteviloIgralec.Text = "Test";
            // 
            // lblSteviloRacunalnik
            // 
            lblSteviloRacunalnik.AutoSize = true;
            lblSteviloRacunalnik.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold);
            lblSteviloRacunalnik.Location = new Point(268, 39);
            lblSteviloRacunalnik.Name = "lblSteviloRacunalnik";
            lblSteviloRacunalnik.Size = new Size(58, 31);
            lblSteviloRacunalnik.TabIndex = 11;
            lblSteviloRacunalnik.Text = "Test";
            // 
            // lstLog
            // 
            lstLog.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstLog.FormattingEnabled = true;
            lstLog.ItemHeight = 20;
            lstLog.Items.AddRange(new object[] { "PRAVILA IGRE VOJNA:", "", "Igralca dobita polovico kupa kart.", "Oba hkrati pokažeta zgornjo karto.", "Tisti z višjo karto zmaga rundo in dobi obe karti.", "", "Če sta karte enaki vrednosti, pride do vojne:", "  -Oba igralca pokažeta četrto karto iz kupa", "  -Zmagovalec dobi vse karte, ki so bile dane v rundi.", "", "Dobljene karte se dajo na stranski kup. ", "Zmagovalec je tisti ki ima največ kart v stranskem kupu", "", "Začni igrati in osvoji svojo prvo zmago" });
            lstLog.Location = new Point(365, 73);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(427, 404);
            lstLog.TabIndex = 12;
            // 
            // lblIgralecStranski
            // 
            lblIgralecStranski.AutoSize = true;
            lblIgralecStranski.BackColor = Color.Transparent;
            lblIgralecStranski.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold);
            lblIgralecStranski.Location = new Point(110, 484);
            lblIgralecStranski.Name = "lblIgralecStranski";
            lblIgralecStranski.Size = new Size(58, 31);
            lblIgralecStranski.TabIndex = 13;
            lblIgralecStranski.Text = "Test";
            // 
            // lblRacunalnikStranski
            // 
            lblRacunalnikStranski.AutoSize = true;
            lblRacunalnikStranski.BackColor = Color.Transparent;
            lblRacunalnikStranski.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRacunalnikStranski.Location = new Point(110, 39);
            lblRacunalnikStranski.Name = "lblRacunalnikStranski";
            lblRacunalnikStranski.Size = new Size(58, 31);
            lblRacunalnikStranski.TabIndex = 14;
            lblRacunalnikStranski.Text = "Test";
            // 
            // btnResetGame
            // 
            btnResetGame.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            btnResetGame.Location = new Point(80, 259);
            btnResetGame.Name = "btnResetGame";
            btnResetGame.Size = new Size(105, 46);
            btnResetGame.TabIndex = 15;
            btnResetGame.Text = "IGRAJ ZNOVA";
            btnResetGame.UseVisualStyleBackColor = true;
            btnResetGame.Click += btnResetGame_Click;
            // 
            // btnPravila
            // 
            btnPravila.Font = new Font("Tempus Sans ITC", 9F, FontStyle.Bold);
            btnPravila.Location = new Point(515, 516);
            btnPravila.Name = "btnPravila";
            btnPravila.Size = new Size(75, 23);
            btnPravila.TabIndex = 16;
            btnPravila.Text = "PRAVILA";
            btnPravila.UseVisualStyleBackColor = true;
            btnPravila.Click += btnPravila_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PapayaWhip;
            ClientSize = new Size(804, 578);
            Controls.Add(btnPravila);
            Controls.Add(btnResetGame);
            Controls.Add(lblRacunalnikStranski);
            Controls.Add(lblIgralecStranski);
            Controls.Add(lstLog);
            Controls.Add(lblSteviloRacunalnik);
            Controls.Add(lblSteviloIgralec);
            Controls.Add(btnIgraj);
            Controls.Add(btnNovaIgra);
            Controls.Add(pbRacunalnikStranskiKup);
            Controls.Add(pbRacunalnik);
            Controls.Add(pbIgralec);
            Controls.Add(pbIgralecStranskiKup);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vojna - igra s Kartami";
            ((System.ComponentModel.ISupportInitialize)pbIgralecStranskiKup).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbIgralec).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbRacunalnikStranskiKup).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbRacunalnik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pbIgralecStranskiKup;
        private PictureBox pbIgralec;
        private PictureBox pbRacunalnikStranskiKup;
        private PictureBox pbRacunalnik;
        private Button btnNovaIgra;
        private Button btnIgraj;
        private Label lblSteviloIgralec;
        private Label lblSteviloRacunalnik;
        private ListBox lstLog;
        private Label lblIgralecStranski;
        private Label lblRacunalnikStranski;
        private Button btnResetGame;
        private Button btnPravila;
    }
}
