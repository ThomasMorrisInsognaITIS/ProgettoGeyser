# Relazione tecnica – Client Desktop Progetto Geyser
  
## 1. Architettura e scelte tecnologiche

Il nostro gruppo ha sviluppato il client Desktop dell’applicazione, realizzato come applicazione Windows Forms in C#. Il client consente di consultare il menu, selezionare i piatti e le relative quantità, calcolare il totale e inviare un ordine al servizio dei fattorini. La comunicazione con il server avviene tramite richieste HTTP agli endpoint REST; il server fornisce i dati del menu e delle città e riceve gli ordini.

Lo stack utilizzato comprende C# e Windows Forms, HttpClient per le richieste HTTP e System.Text.Json per la deserializzazione delle risposte JSON. Sono inoltre utilizzati componenti .NET per la gestione di immagini, file locali e formattazione dei prezzi. Durante i test abbiamo inoltre usato Swagger per verificare la connettività con il server e verificare l'esatto formato delle API. L’indirizzo IP del server viene momentaneamente richiesto all’avvio dell'app; questa soluzione è temporanea in attesa che il server possa essere attivo a un indirizzo web.

Il client conserva una copia locale del menu, comprensiva di dati e immagini, per consentire l’uso dell’applicazione anche quando il server non è raggiungibile. Se non è disponibile neppure una copia salvata valida, viene caricato un menu predefinito incluso hardcoded nel programma.

## 2. Contratto API e integrazione

Gli endpoint utilizzati dal nostro client sono i seguenti:

| Metodo | URL | Uso e dati principali |
|---|---|---|
| GET | `/api/menu` | Recupera l’elenco dei piatti. Il client si aspetta una risposta JSON con `id`, `nomePiatto`, `prezzo`, `descrizione` e `immagineBase64`. |
| GET | `/api/fattorini/citta` | Recupera l’elenco delle città. Il client legge i campi `id`, `citta`, `latitudine` e `longitudine`. |
| POST | `/api/fattorini/ordini` | Invia un ordine in JSON con città, indirizzo, piatti, richieste particolari e intestatario. |

Esempi semplificati dei payload attesi e inviati:

Risposta del server per il menu — esempio illustrativo della struttura deserializzata dal client:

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

    [
      {
        "id": 1,
        "citta": "Roma",
        "latitudine": 41.9,
        "longitudine": 12.5
      } 
    ]

Richiesta inviata per un ordine:

    {
      "citta": "Roma",
      "indirizzo": "Via Esempio 1",
      "piatti": 
      [
        {
         "idPiatto": 1,
         "quantita": 2
        }
      ],
      "richiesteParticolari": "Nessuna",
      "intestatario": "Mario Rossi"
    }

In caso si verifichi un errore di comunicazione con il server, il client lo notifica all'utente e prova a gestire l'errore tramite i dati salvati in locale (in caso si tratti di una richiesta GET, come per il menu e per la lista delle città).

## 3. Sviluppo del modulo e funzionalità

Il client carica correttamente il menu dal server e mostra nome, prezzo, descrizione e immagine dei piatti. L’utente può modificare le quantità nel carrello; il programma aggiorna il totale, visualizzato con formattazione monetaria italiana. Prima dell’invio, una schermata di riepilogo raccoglie intestatario, indirizzo, città e richieste particolari e richiede la conferma dell’ordine. Sono previsti controlli per impedire la conferma se mancano nome, indirizzo o città.

Il menu ricevuto viene salvato localmente insieme alle immagini. In caso di errore di connessione o risposta HTTP non riuscita, il client tenta di usare i dati salvati e comunica all’utente la data dell’ultimo aggiornamento fatto. Se il salvataggio locale non è utilizzabile, viene caricato il menu predefinito incorporato nell’applicazione. Le città hanno una lista locale di ripiego; se la richiesta al server fallisce, il programma segnala l’errore e abilita la selezione basata sui dati presenti localmente.

Le richieste sono asincrone e hanno un timeout configurato. Per le risposte HTTP, EnsureSuccessStatusCode() tratta gli status non riusciti come errori; il client gestisce inoltre timeout, problemi di connessione, URI non valido ed eccezioni generiche, mostrando messaggi all’utente.

Nonostante tutto, ci sono delle funzionalità che potrebbero migliorare il programma ma non sono implementate, come il salvataggio locale delle città dopo una richiesta riuscita e il salvataggio in locale degli ordini falliti, che si potrebbe provare a mandarli successivamente (per esempio al successivo avvio dell'app). Infine, per qualche motivo, fallisce la conversione dell'immagine del secondo piatto, al cui posto viene dunque mostrata l'immagine di default (ciò è probabilmente dovuto a un formato non atteso dell'immagine).

Di seguito due snippet del codice, ridotti ai passaggi essenziali:

La chiamata GET del menu recupera il menu in modo asincrono, verifica che la risposta HTTP sia riuscita e converte il JSON in oggetti utilizzabili dall’interfaccia.

    using (HttpResponseMessage response = await client.GetAsync($"{API_IP}/api/menu"))
    {
      response.EnsureSuccessStatusCode();
      json = await response.Content.ReadAsStringAsync();
    }

    var piattiRicevuti = JsonSerializer.Deserialize<List<PiattoRicevuto>>
        (
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                IncludeFields = true
            }
        );

L’invio dell'ordine usa invece una richiesta POST con contenuto JSON in codifica UTF-8. In caso di successo, il client mostra una conferma e azzera il carrello; in caso di errore, mostra un messaggio e non completa la procedura di azzeramento, permettendo così all'utente di riprovare.

    string json = /* composizione dei dati dell'ordine */;

    using (HttpResponseMessage response = await client.PostAsync( $"{API_IP}/api/fattorini/ordini",new StringContent(json, Encoding.UTF8, "application/json")))
    {
        response.EnsureSuccessStatusCode();
    }

## 4. Coordinamento e lavoro di gruppo

Ci siamo dovuti coordinare relativamente poco con gli altri gruppi; principalmente con quello del server. Infatti, oltre a doverci comunicare ogni volta l'IP per la momentanea modalità di prova, ci siamo confrontati per definire le API necessarie, che cosa dovessero contenere le suddette API e l'ordine degli elementi. Grazie a ciò, abbiamo avuto la certezza che i dati che ricevevamo fossero esattamente come ce li aspettavamo.

### Fiandaca Jasmine Michela

Il mio contributo è simile a quello dei compagni, abbiamo svolto più o meno gli stessi compiti dividendoci il lavoro e collaborando per la realizzazione del progetto.
Ho partecipato all’ideazione, allo sviluppo e alla verifica del funzionamento del codice, risolvendo eventuali problemi ed errori.
Uno dei problemi tecnici riscontrati durante lo sviluppo ha riguardato la conversione delle immagini dei piatti. Le immagini venivano ricevute dal frontend in formato Base64 e dovevano essere convertite in un formato utilizzabile dall’applicazione per poter essere visualizzate correttamente.
Per riscontrare il problema ho chiesto aiuto all’intelligenza artificiale, capendo come risolvere e correggere l’errore della conversazione del formato delle immagini.
Per risolvere abbiamo utilizzato la conversione da Base64 e il caricamento dei dati attraverso un MemoryStream, trasformando successivamente il risultato in un’immagine Bitmap.

### Insogna Thomas Morris

Ho partecipato nella scrittura codice e aiutato in parte a ideare le funzioni del codice.
Un ostacolo si è presentato quando bisognava fare l'eseguibile, perché non avendo un server sempre acceso ogni volta l'IP cambiava, di conseguenza non potevamo mantenere un indirizzo IP fisso all'interno del codice.
Per aggirare questo ostacolo ho creato una scheda che si apre all'avvio de programma chiedendo all'utente l'indirizzo del server.

### Villa Leonardo

Visto che abbiamo scritto il codice principalmente insieme è complicato discernere e ricordarsi chi abbia fatto cosa, ma sono comunque abbastanza sicuro che alcune parti le abbia fatte io. So infatti che ho scritto io il codice per invocare e interpretare le API e per salvare ed attingere dai dati salvati in locale.
A questo proposito, mi ricordo di un errore in particolare che mi sono trovato a fronteggiare; una volta finita la parte che salvava in locale i dati ricevuti dalle API ogni volta che eseguivo e mi connettevo al server lui falliva e faceva fallback al menu hardcoded. Dopo aver compreso l'origine dell'errore ho riesaminato la funzione di salvataggio e ho notato come il codice di allora qualora mancassero le cartelle di salvataggio non le creava, generava eccezione e veniva considerata come fosse errore nella comunicazione. A questo punto, dopo aver corretto l'errore, ho deciso di aggiungere un try catch aggiuntivo per distinguere i problemi durante il salvataggio.

# Download e installazione

Al momento l'applicativo è disponibile solo per windows (sia 32bit sia 64 bit) a questo [link](https://github.com/ThomasMorrisInsognaITIS/ProgettoGeyser/releases/tag/Prerelease1.0.0).

Se si vogliono scaricare direttamente, cliccare sulla seguente tabella:
| Piattaforma | Link |
|---|---|
| Windows 32 bit | [Scarica l’installer](https://github.com/ThomasMorrisInsognaITIS/ProgettoGeyser/releases/download/Prerelease1.0.0/Geyser-win32bit-installer.exe) |
| Windows 64 bit | [Scarica l’installer](https://github.com/ThomasMorrisInsognaITIS/ProgettoGeyser/releases/download/Prerelease1.0.0/Geyser-win64bit-installer.exe) |
