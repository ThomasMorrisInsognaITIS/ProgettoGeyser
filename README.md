Relazione tecnica – Client Desktop
Progetto Ristorante Online
1. Architettura e scelte tecnologiche

Il gruppo ha sviluppato il client Desktop dell’applicazione, realizzato come applicazione Windows Forms in C#. Il client consente di consultare il menu, selezionare i piatti e le relative quantità, calcolare il totale e inviare un ordine al servizio dei fattorini. La comunicazione con il server avviene tramite richieste HTTP agli endpoint REST; il server fornisce i dati del menu e delle città e riceve gli ordini.

Lo stack ricavabile dal codice comprende C# e Windows Forms, HttpClient per le richieste HTTP e System.Text.Json per la deserializzazione delle risposte JSON. Sono inoltre utilizzati componenti .NET per la gestione di immagini, file locali e formattazione dei prezzi. L’indirizzo IP del server viene richiesto all’avvio; se non è valido o non viene inserito, il client assume che il server sia disponibile in locale. Gli strumenti di test e le versioni delle librerie non sono indicati nei materiali forniti.

Il client conserva una copia locale del menu, comprensiva di dati e immagini, per consentire l’uso dell’applicazione quando il server non è raggiungibile. Se non è disponibile neppure una copia salvata valida, viene caricato un menu predefinito incluso nel programma.
2. Contratto API e integrazione

Gli endpoint documentati dal codice del client sono i seguenti:
Metodo	URL	Uso e dati principali
GET	/api/menu	Recupera l’elenco dei piatti. Il client si aspetta una risposta JSON con id, nomePiatto, prezzo, descrizione e immagineBase64.
GET	/api/fattorini/citta	Recupera l’elenco delle città. Il client legge i campi id, citta, latitudine e longitudine.
POST	/api/fattorini/ordini	Invia un ordine in JSON con città, indirizzo, piatti, richieste particolari e intestatario.

Gli URL completi sono composti dal client aggiungendo il percorso all’indirizzo del server, configurato sulla porta 5000. Il codice prevede credenziali per le richieste HTTP; i materiali non specificano il meccanismo di autenticazione adottato dal server.

Esempi semplificati dei payload attesi e inviati:

Risposta del server per il menu — esempio illustrativo della struttura deserializzata dal client:
json

[
  {
    "id": 1,
    "nomePiatto": "Nome del piatto",
    "prezzo": "12.50",
    "descrizione": "Descrizione del piatto",
    "immagineBase64": "..."
  }
]

Risposta del server per le città — esempio illustrativo:
json

[
  {
    "id": 1,
    "citta": "Roma",
    "latitudine": 41.9,
    "longitudine": 12.5
  }
]

Richiesta inviata per un ordine:
json

{
  "citta": "Roma",
  "indirizzo": "Via Esempio 1",
  "piatti": [
    {
      "idPiatto": 1,
      "quantita": 2
    }
  ],
  "richiesteParticolari": "Nessuna",
  "intestatario": "Mario Rossi"
}

I valori degli esempi sono fittizi: i materiali descrivono i nomi e i tipi di campi usati dal client, ma non includono una risposta reale del server né un ordine effettivamente acquisito. Non è documentato un endpoint per la lettura degli ordini.
3. Sviluppo del modulo e funzionalità

Il client carica il menu dal server e mostra nome, prezzo, descrizione e immagine dei piatti. L’utente può modificare le quantità nel carrello; il programma aggiorna il totale, visualizzato con formattazione monetaria italiana. Prima dell’invio, una schermata di riepilogo raccoglie intestatario, indirizzo, città e richieste particolari e richiede la conferma dell’ordine. Sono previsti controlli per impedire la conferma se mancano nome, indirizzo o città.

Il menu ricevuto viene salvato localmente insieme alle immagini. In caso di errore di connessione o risposta HTTP non riuscita, il client tenta di usare i dati salvati e comunica all’utente la data dell’ultimo aggiornamento disponibile. Se il salvataggio locale non è utilizzabile, viene caricato il menu predefinito incorporato nell’applicazione. Le città hanno una lista locale di ripiego; se la richiesta al server fallisce, il programma segnala l’errore e abilita la selezione basata sui dati presenti localmente.

Le richieste sono asincrone e hanno un timeout configurato. Per le risposte HTTP, EnsureSuccessStatusCode() tratta gli status non riusciti come errori; il client gestisce inoltre timeout, problemi di connessione, URI non valido ed eccezioni generiche, mostrando messaggi all’utente. Il codice non distingue esplicitamente i singoli status, come 400, 404 o 500, e non documenta una procedura di nuovo invio dell’ordine.

Di seguito due estratti rappresentativi, ridotti ai passaggi essenziali:
csharp

using (HttpResponseMessage response =
       await client.GetAsync($"{API_IP}/api/menu"))
{
    response.EnsureSuccessStatusCode();
    json = await response.Content.ReadAsStringAsync();
}

var piattiRicevuti =
    JsonSerializer.Deserialize<List<PiattoRicevuto>>(
        json,
        new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = true
        });

La chiamata recupera il menu in modo asincrono, verifica che la risposta HTTP sia riuscita e converte il JSON in oggetti utilizzabili dall’interfaccia.
csharp

string json = /* composizione dei dati dell'ordine */;

using (HttpResponseMessage response =
       await client.PostAsync(
           $"{API_IP}/api/fattorini/ordini",
           new StringContent(json, Encoding.UTF8, "application/json")))
{
    response.EnsureSuccessStatusCode();
}

L’invio usa una richiesta POST con contenuto JSON in codifica UTF-8. In caso di successo, il client mostra una conferma e azzera il carrello; in caso di errore, mostra un messaggio e non completa la procedura di azzeramento.
