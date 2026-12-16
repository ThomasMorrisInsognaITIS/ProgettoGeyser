using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Geyser
{
	public partial class MainForm : Form
	{
		public static string Messaggio {get; set;}
		public static bool Primo {get; set;} = true;
		public static string API_IP = "http://172.16.27.11:5000";
		public static List<string> listaCitta = new List<string> { "Addis Abeba", "Algeri", "Amsterdam", "Asunción", "Atene", "Atlanta", "Auckland", "Bangkok", "Barcellona", "Berlino", "Biella", "Bogotá", "Boston", "Brasilia", "Bruxelles", "Buenos Aires", "Canberra", "Caracas", "Cardiff", "Casablanca", "Chicago", "Città del Messico", "Copenaghen", "Dallas", "Detroit", "Dortmund", "Dubai", "Dublino", "Firenze", "Georgetown", "Giacarta", "Ginevra", "Helsinki", "Hong Kong", "Honolulu", "Houston", "Il Cairo", "Istanbul", "Johannesburg", "Kuala Lumpur", "L'Avana", "Lagos", "Las Vegas", "Lima", "Lisbona", "Liverpool", "Londra", "Los Angeles", "Madrid", "Manila", "Marsiglia", "Miami", "Milano", "Montevideo", "Mosca", "Mumbai", "Nairobi", "Napoli", "New Delhi", "New Orleans", "New York", "Nizza", "Orlando", "Oslo", "Ottawa", "Parigi", "Pechino", "Philadelphia", "Praga", "Quito", "Riad", "Riga", "Roma", "Rosario", "San Francisco", "San Juan", "San Paolo", "Santiago del Cile", "Santo Domingo", "Seattle", "Seul", "Shanghai", "Singapore", "Stoccolma", "Sucre", "Sydney", "Tokyo", "Torino", "Toronto", "Vienna", "Washington" };
		private readonly HttpClient client = new HttpClient(new HttpClientHandler{Credentials = new NetworkCredential("admin", "admin"), PreAuthenticate = true});
		Piatto[] piatti;
		int totalCents = 0;
		public MainForm()
		{
			InitializeComponent();
		}
		private void Caricato(object sender, EventArgs e)
		{
			client.Timeout = TimeSpan.FromMilliseconds(100000);
			DialogResult result;
			using (Form form = new RichiestaIP()) result = form.ShowDialog();
			if (result != DialogResult.OK || !(RichiestaIP.IP=="localhost" || Regex.IsMatch(RichiestaIP.IP, @"^(?:(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])\.){3}(25[0-5]|2[0-4][0-9]|1[0-9]{2}|[1-9]?[0-9])$")))
			{
				MessageBox.Show($"Poichè l'IP non è stato inserito o non è valido, si presume che il server sia attivo in locale.", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
				RichiestaIP.IP = "localhost";
			}
			API_IP = $"http://{RichiestaIP.IP}:5000";
			Inizializzazione();
		}
		private async void Inizializzazione()
		{
			string errorMessage = null;
			try
			{
				string json;
				using (HttpResponseMessage response = await client.GetAsync($"{API_IP}/api/menu"))
				{
					response.EnsureSuccessStatusCode();
					json = await response.Content.ReadAsStringAsync();
				}
				List<PiattoRicevuto> listaRicevuta = JsonSerializer.Deserialize<List<PiattoRicevuto>>(json, new JsonSerializerOptions {PropertyNameCaseInsensitive = true, IncludeFields = true});
				piatti = new Piatto[listaRicevuta.Count];
				for (int i = 0; i < listaRicevuta.Count; i++) piatti[i] = listaRicevuta[i];
				try {SalvaPiattiRicevuti();}
				catch {MessageBox.Show("Salvataggio dei dati in locale fallito.", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);}
				MessageBox.Show("Connessione stabilita con successo, ora si può usare il programma.", "Successo!", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
			}
			catch (TaskCanceledException ex) {errorMessage = $"Connessione API fallita: {ex.Message}";}
			catch (HttpRequestException ex) {errorMessage = $"Errore occorso nella connessione API: {ex.Message}";}
			catch (InvalidOperationException ex) {errorMessage = $"Probabile errore nell'URI specificato: {ex.Message}";}
			catch (Exception ex) {errorMessage = $"Errore generico non classificato (probabilmente server irraggiungibile): {ex.Message}";}
			if (errorMessage!=null)
			{
				MessageBox.Show(errorMessage + $"\n\nIl programma farà uso dei dati salvati in locale, il cui ultimo aggiornamento è stato alla data {MostraDataMenuSalvato()}.", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				FillDefault();
			}
			Cursor = Cursors.Default;
			cmbCibo.Enabled = true;
			cmbCibo.DataSource = piatti;
			cmbCibo.DisplayMember = nameof(Piatto.Nome);
			cmbCibo.SelectedIndex = -1;
			picCarrello.Enabled = true;
			lblNomePrezzo.Visible = false;
			lblQuantita.Visible = false;
			picCibo.Visible = false;
			picMinus.Visible = false;
			picPlus.Visible = false;
			lblDescrizione.Visible = false;
		}
		private void SalvaPiattiRicevuti()
		{
			string dir = Path.Combine(AppContext.BaseDirectory, "save");
            Directory.CreateDirectory(Path.Combine(dir, "immagini"));
            using (StreamWriter sw = new StreamWriter(Path.Combine(dir, "data.csv"))) foreach (Piatto piatto in piatti)
			{
				sw.WriteLine(piatto);
				piatto.immagine.Save(Path.Combine(dir, "immagini", piatto.id + ".png"), ImageFormat.Png);
			}
		}
		private string MostraDataMenuSalvato()
		{
			string csv = Path.Combine(AppContext.BaseDirectory, "save", "data.csv");
			if (File.Exists(csv)) return File.GetLastWriteTime(csv).ToString("dd/MM/yyyy HH:mm");
			return "non trovata (errore)";
		}
		private void FillDefault()
		{
			string dir = Path.Combine(AppContext.BaseDirectory, "save"), csv = Path.Combine(dir, "data.csv");
			try
			{
				if (!File.Exists(csv)) throw new FileNotFoundException();
				List<Piatto> piattiSalvati = new List<Piatto>();
				foreach (string line in File.ReadAllLines(csv))
				{
					if (string.IsNullOrWhiteSpace(line)) continue;
					string[] campi = line.Split('|');
					if (campi.Length != 4) throw new FormatException("Formato non valido nel file data.csv.");
					int id = int.Parse(campi[0]), prezzo = int.Parse(campi[3]);
					string nome = campi[1], descrizione = campi[2], imagePath = Path.Combine(dir, "immagini", $"{id}.png");
					if (!File.Exists(imagePath)) throw new FileNotFoundException($"Immagine salvata non trovata: {imagePath}");
					using (Image immagineDaFile = Image.FromFile(imagePath)) piattiSalvati.Add(new Piatto(id, nome, prezzo, descrizione, new Bitmap(immagineDaFile)));
				}
				if (piattiSalvati.Count == 0) throw new FormatException("Il menu salvato è vuoto.");
				piatti = piattiSalvati.ToArray();
			}
			catch (Exception e)
			{
				MessageBox.Show($"Impossibile caricare il menu salvato: {e.Message}\n\nVerrà usato il menu predefinito; alto rischio di cambiamento del menu.","Errore!", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);
				piatti = new Piatto[]
				{
					new Piatto(1,"Linguine del caldo abisso", 2300, "Speciali linguine fatte con la tipica competenza culinaria italiana unita con l'unicità dell'Islanda, per riscaldarvi il cuore nel gelido abisso.", Properties.Resources.Image1),
					new Piatto(2,"Carbonara glaciale", 2100, "Uno dei classici della cucina italiana reso unico da aggiunte quali guanciale di foca, uova di puffin (cos'è meglio non saperlo) e pecorino di vacca da latte islandese.", Properties.Resources.Image2),
					new Piatto(3,"FocaCola (2L)", 1200, "Ricetta segreta del Seal Adhibition Manager; non fatevi scrupoli che non potete mantenere...", Properties.Resources.Image3),
					new Piatto(4,"Fritto non misto di gamberi", 1400, "Potreste essere abituati al tipico fritto misto, ma non lo rendiamo unico: NON MISTO!", Properties.Resources.Image4),
					new Piatto(5,"Acqua di geyser", 150, "Acqua di sorgente estratta direttamente dai geyser, disponibile frizzante o naturale ma non ferrarelle.", Properties.Resources.Image5),
					new Piatto(6,"Gravy di foca", 500, "Delizioso sugo di contorno ottenuto dalla lenta cottura delle foche (non consigliato se siete del WWF).", Properties.Resources.Image6),
					new Piatto(7,"Litro di olio di grasso di foca", 1300, "Se dopo esservi ingozzati da noi sentite la mobilità venirvi meno, non disperate; basta che lubrifichiate!.", Properties.Resources.Image7),
					new Piatto(8,"Filetto di foca al pepe verde", 1800, "Filetto di foca a cottura lenta cotto con panna da latte fresco di vacca islandese, pepe verde e brandy; sì, il nostro obiettivo è estringuere le foche.", Properties.Resources.Image8),
					new Piatto(9,"(Soup)er zuppa", 2200, "Per essere come souperman, ti basterà sgolarti questo fantastico brodo di foca con alghe saccarine e brune islandesi, uova di puffin e pescato del giorno.", Properties.Resources.Image9),
					new Piatto(10,"Creme caramel alla fumarola", 900, "Dolce composto da uova di puffin, zucchero semolato, latte di vacca islandese, vaniglia del capoverde (cottura lenta a bagnomaria nel geyser) e niente foca! (strano ma vero)", Properties.Resources.Image10)
				};
			}
		}
		private async void Carrello(object sender, EventArgs e)
		{
			if (totalCents == 0)
			{
				MessageBox.Show("Non hai ancora ordinato nulla.", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			Messaggio = "Ecco i piatti che hai ordinato:\r\n\r\n";
			List<Ordine> ordini = new List<Ordine>();
			foreach (Piatto piatto in piatti) if (piatto.quantita != 0)
			{
				ordini.Add(new Ordine(piatto));
				Messaggio += $"{piatto.nomePiatto}\r\n—Quantità: {piatto.quantita}\r\n—Costo: {Monetify(piatto.prezzo * piatto.quantita)}\r\n\r\n";
			}
			Messaggio += $"\r\n\r\nTotale: {Monetify(totalCents)}";
			DialogResult result;
			using (Form form = new FinalizzazioneOrdine()) result = form.ShowDialog();
			if (result == DialogResult.OK)
			{
				Cursor = Cursors.WaitCursor;
				string json = "{\"citta\": \"" +FinalizzazioneOrdine.NomeCitta + "\",\"indirizzo\": \"" + FinalizzazioneOrdine.Indirizzo + "\",\"piatti\": " + "[" + string.Join(",", ordini) + "]" + ",\"richiesteParticolari\": \"" + FinalizzazioneOrdine.Richieste + "\",\"intestatario\": \"" + FinalizzazioneOrdine.Nome + "\"}";
				try
				{
					using (HttpResponseMessage response = await client.PostAsync($"{API_IP}/api/fattorini/ordini", new StringContent(json, Encoding.UTF8, "application/json"))) response.EnsureSuccessStatusCode();
					MessageBox.Show("L'ordine è stato inviato con successo!", "Ordine inviato", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
					foreach (Piatto piatto in piatti) piatto.quantita = 0;
					totalCents = 0;
					lblQuantita.Text = "0";
					lstAcquisti.Items.Clear();
				}
				catch (HttpRequestException ex) {MessageBox.Show($"Invio dell'ordine fallito: {ex.Message}", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);}
				catch (TaskCanceledException ex) {MessageBox.Show($"Invio dell'ordine scaduto o annullato: {ex.Message}", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);}
				catch (Exception ex) {MessageBox.Show($"Errore generico non previsto: {ex.Message}", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);}
				Cursor = Cursors.Default;
			}
		}
		private void Minus(object sender, EventArgs e)
		{
			int index = cmbCibo.SelectedIndex;
			if (piatti[index].quantita==0)
			{
				MessageBox.Show("Di quel piatto non ce n'erano già nel carrello!", "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
				return;
			}
			piatti[index].quantita--;
			lblQuantita.Text = piatti[index].quantita.ToString();
			totalCents -= piatti[index].prezzo;
			Aggiorna();
		}
		private void Plus(object sender, EventArgs e)
		{
			int index = cmbCibo.SelectedIndex;
			piatti[index].quantita++;
			lblQuantita.Text = piatti[index].quantita.ToString();
			totalCents += piatti[index].prezzo;
			Aggiorna();
		}
		private void Aggiorna()
		{
			lstAcquisti.Items.Clear();
			if (totalCents != 0)
			{
				lstAcquisti.Items.AddRange(new string[] { "Ecco cosa stai ordinando:", "", "" });
				for (int i = 0; i < piatti.Length; i++) if (piatti[i].quantita != 0) lstAcquisti.Items.AddRange(new string[] { piatti[i].nomePiatto, "Quantità: " + piatti[i].quantita, "Prezzo: " + Monetify(piatti[i].prezzo * piatti[i].quantita), "" });
				lstAcquisti.Items.Add("");
				lstAcquisti.Items.Add("Totale: " + Monetify(totalCents));
			}
		}
		private void CambioProdotto(object sender, EventArgs e)
		{
			int index = cmbCibo.SelectedIndex;
			if (index == -1) return;
			lblNomePrezzo.Text = piatti[index].nomePiatto + " | " + Monetify(piatti[index].prezzo);
			lblQuantita.Text = piatti[index].quantita.ToString();
			picCibo.Image = piatti[index].immagine;
			lblDescrizione.Text = piatti[index].descrizione;
			lblNomePrezzo.Visible = true;
			lblQuantita.Visible = true;
			picCibo.Visible = true;
			picMinus.Visible = true;
			picPlus.Visible = true;
			lblDescrizione.Visible = true;
		}
		private string Monetify(int cents) {return (cents / 100m).ToString("C", CultureInfo.GetCultureInfo("it-IT"));}
		public class PiattoRicevuto
		{
			public int id;
			public string nomePiatto, prezzo, descrizione, immagineBase64;
			public PiattoRicevuto(int id, string nomePiatto, string prezzo, string descrizione, string immagineBase64)
			{
				this.id = id;
				this.nomePiatto = nomePiatto;
				this.prezzo = prezzo;
				this.descrizione = descrizione;
				this.immagineBase64 = immagineBase64;

			}
			public static implicit operator Piatto(PiattoRicevuto piatto)
			{
				Image tmp = Properties.Resources.Logo;
				//Questa riga serviva per gestire questo specifico record il cui prezzo era così formattato
				if (piatto.prezzo == "13/l")
				{
					piatto.prezzo = "13";
					piatto.nomePiatto = "Litro di olio di grasso di foca";
				}
				try {using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(piatto.immagineBase64))) using (Image img = Image.FromStream(ms)) tmp = new Bitmap(img);}
				catch {MessageBox.Show("Errore nell'immagine del piatto " + piatto.nomePiatto, "Errore!", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);}
				return new Piatto(piatto.id, piatto.nomePiatto, (int)(100 * decimal.Parse(piatto.prezzo, CultureInfo.InvariantCulture)), piatto.descrizione, tmp);
			}
		}
		public class Piatto
		{
			public int id, prezzo, quantita;
			public string nomePiatto, descrizione;
			public Image immagine;
			public string Nome {get {return nomePiatto;}}
			public Piatto(int id, string nomePiatto, int prezzo, string descrizione, Image immagine)
			{
				this.id = id;
				this.nomePiatto = nomePiatto;
				this.prezzo = prezzo;
				this.descrizione = descrizione;
				this.immagine = immagine;
				quantita = 0;
			}
			public override string ToString() { return id + "|" + nomePiatto + "|" + descrizione + "|" + prezzo; }
		}
		public class Ordine
		{
			readonly int id, quantita;
			public Ordine(Piatto piatto)
			{
				id = piatto.id;
				quantita = piatto.quantita;
			}
			public override string ToString() {return $"{{\"idPiatto\": {id},\"quantita\": {quantita}}}";}
		}
	}
}
