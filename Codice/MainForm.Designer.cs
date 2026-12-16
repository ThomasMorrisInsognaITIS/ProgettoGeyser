using System.Drawing;

namespace Geyser
{
    partial class MainForm
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblRagione = new System.Windows.Forms.Label();
            this.pnlAzienda = new System.Windows.Forms.Panel();
            this.lblDescAzienda = new System.Windows.Forms.Label();
            this.pnlOrdine = new System.Windows.Forms.Panel();
            this.lblSelect = new System.Windows.Forms.Label();
            this.lblDescrizione = new System.Windows.Forms.Label();
            this.lstAcquisti = new System.Windows.Forms.ListBox();
            this.cmbCibo = new System.Windows.Forms.ComboBox();
            this.picMinus = new System.Windows.Forms.PictureBox();
            this.picPlus = new System.Windows.Forms.PictureBox();
            this.lblQuantita = new System.Windows.Forms.Label();
            this.lblNomePrezzo = new System.Windows.Forms.Label();
            this.picCibo = new System.Windows.Forms.PictureBox();
            this.picCarrello = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlAzienda.SuspendLayout();
            this.pnlOrdine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMinus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCibo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCarrello)).BeginInit();
            this.SuspendLayout();
            // 
            // picLogo
            // 
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(12, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(134, 119);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;
            // 
            // lblRagione
            // 
            this.lblRagione.AutoSize = true;
            this.lblRagione.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRagione.Location = new System.Drawing.Point(21, 137);
            this.lblRagione.Name = "lblRagione";
            this.lblRagione.Size = new System.Drawing.Size(135, 25);
            this.lblRagione.TabIndex = 2;
            this.lblRagione.Text = "Geyser Spa";
            // 
            // pnlAzienda
            // 
            this.pnlAzienda.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlAzienda.Controls.Add(this.lblDescAzienda);
            this.pnlAzienda.Controls.Add(this.picLogo);
            this.pnlAzienda.Controls.Add(this.lblRagione);
            this.pnlAzienda.Location = new System.Drawing.Point(0, 0);
            this.pnlAzienda.Name = "pnlAzienda";
            this.pnlAzienda.Size = new System.Drawing.Size(243, 515);
            this.pnlAzienda.TabIndex = 3;
            // 
            // lblDescAzienda
            // 
            this.lblDescAzienda.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescAzienda.Location = new System.Drawing.Point(12, 176);
            this.lblDescAzienda.Name = "lblDescAzienda";
            this.lblDescAzienda.Size = new System.Drawing.Size(216, 308);
            this.lblDescAzienda.TabIndex = 10;
            this.lblDescAzienda.Text = "Azienda specializzata nella cottura tramite geyser di foche e gamberi.\r\nSituata a" +
    " Hveravellir.";
            // 
            // pnlOrdine
            // 
            this.pnlOrdine.Controls.Add(this.lblSelect);
            this.pnlOrdine.Controls.Add(this.lblDescrizione);
            this.pnlOrdine.Controls.Add(this.lstAcquisti);
            this.pnlOrdine.Controls.Add(this.cmbCibo);
            this.pnlOrdine.Controls.Add(this.picMinus);
            this.pnlOrdine.Controls.Add(this.picPlus);
            this.pnlOrdine.Controls.Add(this.lblQuantita);
            this.pnlOrdine.Controls.Add(this.lblNomePrezzo);
            this.pnlOrdine.Controls.Add(this.picCibo);
            this.pnlOrdine.Controls.Add(this.picCarrello);
            this.pnlOrdine.Location = new System.Drawing.Point(234, 0);
            this.pnlOrdine.Name = "pnlOrdine";
            this.pnlOrdine.Size = new System.Drawing.Size(702, 515);
            this.pnlOrdine.TabIndex = 4;
            // 
            // lblSelect
            // 
            this.lblSelect.AutoSize = true;
            this.lblSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelect.Location = new System.Drawing.Point(15, 35);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(123, 16);
            this.lblSelect.TabIndex = 9;
            this.lblSelect.Text = "Seleziona un piatto:";
            // 
            // lblDescrizione
            // 
            this.lblDescrizione.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrizione.Location = new System.Drawing.Point(75, 341);
            this.lblDescrizione.Name = "lblDescrizione";
            this.lblDescrizione.Size = new System.Drawing.Size(250, 117);
            this.lblDescrizione.TabIndex = 8;
            this.lblDescrizione.Text = "Descrizione";
            this.lblDescrizione.Visible = false;
            // 
            // lstAcquisti
            // 
            this.lstAcquisti.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lstAcquisti.FormattingEnabled = true;
            this.lstAcquisti.HorizontalScrollbar = true;
            this.lstAcquisti.Location = new System.Drawing.Point(449, 114);
            this.lstAcquisti.Name = "lstAcquisti";
            this.lstAcquisti.Size = new System.Drawing.Size(236, 316);
            this.lstAcquisti.TabIndex = 7;
            this.lstAcquisti.TabStop = false;
            // 
            // cmbCibo
            // 
            this.cmbCibo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCibo.Enabled = false;
            this.cmbCibo.FormattingEnabled = true;
            this.cmbCibo.Location = new System.Drawing.Point(153, 34);
            this.cmbCibo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbCibo.Name = "cmbCibo";
            this.cmbCibo.Size = new System.Drawing.Size(236, 21);
            this.cmbCibo.TabIndex = 6;
            this.cmbCibo.SelectedIndexChanged += new System.EventHandler(this.CambioProdotto);
            // 
            // picMinus
            // 
            this.picMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMinus.Image = ((System.Drawing.Image)(resources.GetObject("picMinus.Image")));
            this.picMinus.Location = new System.Drawing.Point(120, 287);
            this.picMinus.Name = "picMinus";
            this.picMinus.Size = new System.Drawing.Size(35, 32);
            this.picMinus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMinus.TabIndex = 5;
            this.picMinus.TabStop = false;
            this.picMinus.Visible = false;
            this.picMinus.Click += new System.EventHandler(this.Minus);
            // 
            // picPlus
            // 
            this.picPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picPlus.Image = ((System.Drawing.Image)(resources.GetObject("picPlus.Image")));
            this.picPlus.Location = new System.Drawing.Point(245, 287);
            this.picPlus.Name = "picPlus";
            this.picPlus.Size = new System.Drawing.Size(38, 32);
            this.picPlus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlus.TabIndex = 4;
            this.picPlus.TabStop = false;
            this.picPlus.Visible = false;
            this.picPlus.Click += new System.EventHandler(this.Plus);
            // 
            // lblQuantita
            // 
            this.lblQuantita.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantita.Location = new System.Drawing.Point(170, 290);
            this.lblQuantita.Name = "lblQuantita";
            this.lblQuantita.Size = new System.Drawing.Size(60, 29);
            this.lblQuantita.TabIndex = 3;
            this.lblQuantita.Text = "Quantita";
            this.lblQuantita.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblQuantita.Visible = false;
            // 
            // lblNomePrezzo
            // 
            this.lblNomePrezzo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomePrezzo.Location = new System.Drawing.Point(90, 232);
            this.lblNomePrezzo.Name = "lblNomePrezzo";
            this.lblNomePrezzo.Size = new System.Drawing.Size(220, 37);
            this.lblNomePrezzo.TabIndex = 2;
            this.lblNomePrezzo.Text = "Nome e prezzo";
            this.lblNomePrezzo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNomePrezzo.Visible = false;
            // 
            // picCibo
            // 
            this.picCibo.Image = ((System.Drawing.Image)(resources.GetObject("picCibo.Image")));
            this.picCibo.Location = new System.Drawing.Point(90, 93);
            this.picCibo.Name = "picCibo";
            this.picCibo.Size = new System.Drawing.Size(220, 120);
            this.picCibo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCibo.TabIndex = 1;
            this.picCibo.TabStop = false;
            this.picCibo.Visible = false;
            // 
            // picCarrello
            // 
            this.picCarrello.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCarrello.Enabled = false;
            this.picCarrello.Image = ((System.Drawing.Image)(resources.GetObject("picCarrello.Image")));
            this.picCarrello.Location = new System.Drawing.Point(576, 15);
            this.picCarrello.Name = "picCarrello";
            this.picCarrello.Size = new System.Drawing.Size(100, 76);
            this.picCarrello.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCarrello.TabIndex = 0;
            this.picCarrello.TabStop = false;
            this.picCarrello.Click += new System.EventHandler(this.Carrello);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(934, 514);
            this.Controls.Add(this.pnlOrdine);
            this.Controls.Add(this.pnlAzienda);
            this.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Geyser";
            this.Load += new System.EventHandler(this.Caricato);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlAzienda.ResumeLayout(false);
            this.pnlAzienda.PerformLayout();
            this.pnlOrdine.ResumeLayout(false);
            this.pnlOrdine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMinus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCibo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCarrello)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblRagione;
        private System.Windows.Forms.Panel pnlAzienda;
        private System.Windows.Forms.Panel pnlOrdine;
        private System.Windows.Forms.PictureBox picMinus;
        private System.Windows.Forms.PictureBox picPlus;
        private System.Windows.Forms.Label lblQuantita;
        private System.Windows.Forms.Label lblNomePrezzo;
        private System.Windows.Forms.PictureBox picCibo;
        private System.Windows.Forms.PictureBox picCarrello;
        private System.Windows.Forms.ComboBox cmbCibo;
        private System.Windows.Forms.ListBox lstAcquisti;
        private System.Windows.Forms.Label lblDescrizione;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.Label lblDescAzienda;
    }
}

