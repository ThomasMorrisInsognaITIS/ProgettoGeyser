namespace Geyser
{
    partial class RichiestaIP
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
            this.lblRichiesta = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnConferma = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblRichiesta
            // 
            this.lblRichiesta.AutoSize = true;
            this.lblRichiesta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRichiesta.Location = new System.Drawing.Point(45, 94);
            this.lblRichiesta.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRichiesta.Name = "lblRichiesta";
            this.lblRichiesta.Size = new System.Drawing.Size(183, 18);
            this.lblRichiesta.TabIndex = 0;
            this.lblRichiesta.Text = "Inserisci l\'IP del server:";
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(263, 92);
            this.txtIP.Margin = new System.Windows.Forms.Padding(4);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(132, 22);
            this.txtIP.TabIndex = 1;
            this.txtIP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TastoPremuto);
            // 
            // btnConferma
            // 
            this.btnConferma.Location = new System.Drawing.Point(189, 180);
            this.btnConferma.Margin = new System.Windows.Forms.Padding(4);
            this.btnConferma.Name = "btnConferma";
            this.btnConferma.Size = new System.Drawing.Size(100, 28);
            this.btnConferma.TabIndex = 2;
            this.btnConferma.Text = "Conferma";
            this.btnConferma.UseVisualStyleBackColor = true;
            this.btnConferma.Click += new System.EventHandler(this.ConfermaIP);
            // 
            // RichiestaIP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(504, 267);
            this.Controls.Add(this.btnConferma);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.lblRichiesta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "RichiestaIP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Richiesta dell\'IP del server";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRichiesta;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnConferma;
    }
}
