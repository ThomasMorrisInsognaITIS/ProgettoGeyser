using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Geyser.MainForm;

namespace Geyser
{
	public partial class FinalizzazioneOrdine : Form
	{
		public static string Nome {get; set;}
		public static string NomeCitta {get; set;}
		public static string Richieste {get; set;}
		public static string Indirizzo {get; set;}
		static readonly HttpClient client = new HttpClient(new HttpClientHandler {Credentials = new NetworkCredential("admin", "admin"), PreAuthenticate = true});
		readonly string API_IP = MainForm.API_IP;
		public FinalizzazioneOrdine()
		{
			InitializeComponent();
			txtRicapitolazione.Text = MainForm.Messaggio;
			cmbCitta.DataSource = listaCitta;
			if (Primo)
			{
				cmbCitta.Enabled = false;
				client.Timeout = TimeSpan.FromMilliseconds(5000);
				Primo = false;
				InvocazioneCitta();
			}
			else
            {
                cmbCitta.Cursor = Cursors.Default;
                if (!string.IsNullOrEmpty(NomeCitta)) cmbCitta.SelectedItem = NomeCitta;
			}
			txtNome.Text = Nome;
			txtIndirizzo.Text = Indirizzo;
			txtRichieste.Text = Richieste;
		}
		private async void InvocazioneCitta()
		{
			string errorMessage = null;
			try
			{
				string json;
				using (HttpResponseMessage response = await client.GetAsync($"{API_IP}/api/fattorini/citta"))
				{
					response.EnsureSuccessStatusCode();
					json = await response.Content.ReadAsStringAsync();
				}
				var opzioni = new JsonSerializerOptions {PropertyNameCaseInsensitive = true, IncludeFields=true};
				List<Citta> listaRicevuta = JsonSerializer.Deserialize<List<Citta>>(json, opzioni);
				listaCitta.Clear();
				foreach (Citta citta in listaRicevuta) listaCitta.Add(citta.citta);
			}
			catch (TaskCanceledException ex) { errorMessage = $"Connessione API fallita: {ex.Message}"; }
			catch (HttpRequestException ex) { errorMessage = $"Errore occorso nella connessione API: {ex.Message}"; }
			catch (InvalidOperationException ex) { errorMessage = $"Probabile errore nell'URI specificato: {ex.Message}"; }
			catch (Exception ex) { errorMessage = $"Errore generico non classificato (probabilmente server irraggiungibile): {ex.Message}"; }
			if (errorMessage != null) MessageBox.Show(errorMessage + $"\n\nIl programma farà uso dei dati salvati in locale.", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
			cmbCitta.Cursor = Cursors.Default;
			cmbCitta.Enabled = true;
		}
		private class Citta
		{
			public int id;
			public string citta;
			public double latitudine;
			public double longitudine;
			public Citta(int id, string citta, double latitudine, double longitudine)
			{
				this.id = id;
				this.citta = citta;
				this.latitudine = latitudine;
				this.longitudine = longitudine;
			}
		}
		private void Finalizzazione(object sender, EventArgs e)
		{
			if (!cmbCitta.Enabled) 
			{
				MessageBox.Show("La selezione delle città non ha ancora fiinito di caricarsi", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return; 
			}
			if (string.IsNullOrWhiteSpace(txtNome.Text)) 
			{
				MessageBox.Show("Inserisci un nome per l'intestatario", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			if (string.IsNullOrWhiteSpace(txtIndirizzo.Text))
			{
				MessageBox.Show("Inserisci un indirizzo per la consegna", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			if (string.IsNullOrWhiteSpace(cmbCitta.Text))
			{
				MessageBox.Show("Inserisci una città per la consegna", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			if (MessageBox.Show(txtRicapitolazione.Text, "Sei sicuro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No) return;
			DialogResult = DialogResult.OK;
			SalvaProprieta();
			Close();
		}
		private void Annullamento(object sender, EventArgs e)
		{
			if (!cmbCitta.Enabled)
			{
				MessageBox.Show("La selezione delle città non ha ancora fiinito di caricarsi", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			SalvaProprieta();
			DialogResult = DialogResult.Abort;
			Close();
		}
		private void SalvaProprieta()
		{
			Nome = txtNome.Text;
			NomeCitta = cmbCitta.Text;
			Indirizzo = txtIndirizzo.Text;
			Richieste = txtRichieste.Text;
		}
	}
}
