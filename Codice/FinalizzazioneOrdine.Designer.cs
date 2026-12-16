namespace Geyser
{
    partial class FinalizzazioneOrdine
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
            this.btnFinalizza = new System.Windows.Forms.Button();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtRichieste = new System.Windows.Forms.TextBox();
            this.cmbCitta = new System.Windows.Forms.ComboBox();
            this.lblCitta = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblRichieste = new System.Windows.Forms.Label();
            this.btnAnnulla = new System.Windows.Forms.Button();
            this.txtRicapitolazione = new System.Windows.Forms.TextBox();
            this.lblRicapitolazione = new System.Windows.Forms.Label();
            this.txtIndirizzo = new System.Windows.Forms.TextBox();
            this.lblIndirizzo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnFinalizza
            // 
            this.btnFinalizza.Location = new System.Drawing.Point(847, 418);
            this.btnFinalizza.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFinalizza.Name = "btnFinalizza";
            this.btnFinalizza.Size = new System.Drawing.Size(93, 54);
            this.btnFinalizza.TabIndex = 5;
            this.btnFinalizza.Text = "Completa ordine";
            this.btnFinalizza.UseVisualStyleBackColor = true;
            this.btnFinalizza.Click += new System.EventHandler(this.Finalizzazione);
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(880, 199);
            this.txtNome.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(100, 22);
            this.txtNome.TabIndex = 3;
            // 
            // txtRichieste
            // 
            this.txtRichieste.Location = new System.Drawing.Point(817, 286);
            this.txtRichieste.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtRichieste.Multiline = true;
            this.txtRichieste.Name = "txtRichieste";
            this.txtRichieste.Size = new System.Drawing.Size(419, 74);
            this.txtRichieste.TabIndex = 4;
            // 
            // cmbCitta
            // 
            this.cmbCitta.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.cmbCitta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCitta.FormattingEnabled = true;
            this.cmbCitta.Location = new System.Drawing.Point(880, 62);
            this.cmbCitta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbCitta.Name = "cmbCitta";
            this.cmbCitta.Size = new System.Drawing.Size(121, 24);
            this.cmbCitta.TabIndex = 1;
            // 
            // lblCitta
            // 
            this.lblCitta.AutoSize = true;
            this.lblCitta.Location = new System.Drawing.Point(736, 62);
            this.lblCitta.Name = "lblCitta";
            this.lblCitta.Size = new System.Drawing.Size(113, 16);
            this.lblCitta.TabIndex = 4;
            this.lblCitta.Text = "Città di consegna:";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(661, 203);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(186, 16);
            this.lblNome.TabIndex = 5;
            this.lblNome.Text = "Nome e cognome intestatario:";
            // 
            // lblRichieste
            // 
            this.lblRichieste.AutoSize = true;
            this.lblRichieste.Location = new System.Drawing.Point(661, 289);
            this.lblRichieste.Name = "lblRichieste";
            this.lblRichieste.Size = new System.Drawing.Size(128, 16);
            this.lblRichieste.TabIndex = 6;
            this.lblRichieste.Text = "Richieste particolari:";
            // 
            // btnAnnulla
            // 
            this.btnAnnulla.Location = new System.Drawing.Point(1076, 418);
            this.btnAnnulla.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAnnulla.Name = "btnAnnulla";
            this.btnAnnulla.Size = new System.Drawing.Size(93, 54);
            this.btnAnnulla.TabIndex = 6;
            this.btnAnnulla.Text = "Annulla ordine";
            this.btnAnnulla.UseVisualStyleBackColor = true;
            this.btnAnnulla.Click += new System.EventHandler(this.Annullamento);
            // 
            // txtRicapitolazione
            // 
            this.txtRicapitolazione.AcceptsReturn = true;
            this.txtRicapitolazione.AcceptsTab = true;
            this.txtRicapitolazione.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtRicapitolazione.Location = new System.Drawing.Point(16, 138);
            this.txtRicapitolazione.Margin = new System.Windows.Forms.Padding(4);
            this.txtRicapitolazione.Multiline = true;
            this.txtRicapitolazione.Name = "txtRicapitolazione";
            this.txtRicapitolazione.ReadOnly = true;
            this.txtRicapitolazione.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRicapitolazione.ShortcutsEnabled = false;
            this.txtRicapitolazione.Size = new System.Drawing.Size(584, 371);
            this.txtRicapitolazione.TabIndex = 8;
            this.txtRicapitolazione.TabStop = false;
            // 
            // lblRicapitolazione
            // 
            this.lblRicapitolazione.AutoSize = true;
            this.lblRicapitolazione.Location = new System.Drawing.Point(35, 87);
            this.lblRicapitolazione.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRicapitolazione.Name = "lblRicapitolazione";
            this.lblRicapitolazione.Size = new System.Drawing.Size(144, 16);
            this.lblRicapitolazione.TabIndex = 9;
            this.lblRicapitolazione.Text = "Ricapitolazione ordine:";
            // 
            // txtIndirizzo
            // 
            this.txtIndirizzo.Location = new System.Drawing.Point(880, 138);
            this.txtIndirizzo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtIndirizzo.Name = "txtIndirizzo";
            this.txtIndirizzo.Size = new System.Drawing.Size(100, 22);
            this.txtIndirizzo.TabIndex = 2;
            // 
            // lblIndirizzo
            // 
            this.lblIndirizzo.AutoSize = true;
            this.lblIndirizzo.Location = new System.Drawing.Point(795, 138);
            this.lblIndirizzo.Name = "lblIndirizzo";
            this.lblIndirizzo.Size = new System.Drawing.Size(58, 16);
            this.lblIndirizzo.TabIndex = 11;
            this.lblIndirizzo.Text = "Indirizzo:";
            // 
            // FinalizzazioneOrdine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(1252, 558);
            this.Controls.Add(this.lblIndirizzo);
            this.Controls.Add(this.txtIndirizzo);
            this.Controls.Add(this.lblRicapitolazione);
            this.Controls.Add(this.txtRicapitolazione);
            this.Controls.Add(this.btnAnnulla);
            this.Controls.Add(this.lblRichieste);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblCitta);
            this.Controls.Add(this.cmbCitta);
            this.Controls.Add(this.txtRichieste);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.btnFinalizza);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FinalizzazioneOrdine";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FinalizzazioneOrdine";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFinalizza;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtRichieste;
        private System.Windows.Forms.ComboBox cmbCitta;
        private System.Windows.Forms.Label lblCitta;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblRichieste;
        private System.Windows.Forms.Button btnAnnulla;
        private System.Windows.Forms.TextBox txtRicapitolazione;
        private System.Windows.Forms.Label lblRicapitolazione;
        private System.Windows.Forms.TextBox txtIndirizzo;
        private System.Windows.Forms.Label lblIndirizzo;
    }
}
