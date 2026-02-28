# SmartTimbra - Guida Utente Completa

## Indice
1. [Introduzione](#introduzione)
2. [Accesso al Sistema](#accesso-al-sistema)
3. [Guida per Dipendenti](#guida-per-dipendenti)
4. [Guida per Manager](#guida-per-manager)
5. [Guida per Amministratori](#guida-per-amministratori)
6. [Modalità di Timbratura](#modalità-di-timbratura)
7. [FAQ](#faq)

---

## Introduzione

SmartTimbra è un sistema completo di rilevazione presenze dipendenti che supporta:
- Badge virtuali (codici QR)
- Badge fisici NFC
- Gestione multipla ruoli (Admin, Manager, Employee)
- Statistiche e reportistica avanzata
- Interfaccia web responsive

---

## Accesso al Sistema

### URL di Accesso
- **Frontend:** http://localhost:5173
- **Backend API:** http://localhost:5000
- **Swagger API Docs:** http://localhost:5000/swagger

### Credenziali di Test

#### Amministratore
- **Username:** admin
- **Password:** admin123
- **Capacità:** Gestione completa sistema, utenti, reparti, visualizzazione di tutte le timbrature

#### Manager
- **Username:** manager
- **Password:** manager123
- **Capacità:** Visualizzazione team, statistiche reparto, monitoraggio presenze

#### Dipendente
- **Username:** employee
- **Password:** employee123
- **Capacità:** Timbratura personale, visualizzazione storico, download badge

---

## Guida per Dipendenti

### Dashboard Dipendente

Quando accedi come dipendente, vedrai:

1. **Pannello di Stato**
   - Stato attuale (Entrato/Non in Sede)
   - Orario ultima timbratura
   - Ore lavorate oggi

2. **Pulsanti Azione Rapida**
   - **Timbra Entrata/Uscita:** Timbratura manuale con badge virtuale
   - **Scarica Badge:** Download QR code personale in formato PNG
   - **Vai al Lettore:** Accesso alla modalità scanner

### Timbrare Entrata/Uscita

**Metodo 1: Badge Virtuale (Self-Service)**
1. Clicca sul pulsante "Timbra Entrata" nella dashboard
2. Il sistema registra automaticamente la timbratura
3. Il pulsante cambierà in "Timbra Uscita" quando sei in sede

**Metodo 2: Scanner QR Code**
1. Clicca su "Vai al Lettore" o naviga su "Lettore" nel menu
2. Seleziona modalità "QR Code"
3. Inquadra il tuo badge QR con la fotocamera del dispositivo
4. Il sistema riconosce automaticamente se è entrata o uscita

**Metodo 3: Lettore NFC (solo Android Chrome)**
1. Clicca su "Vai al Lettore"
2. Seleziona modalità "NFC"
3. Avvicina il badge fisico al tablet/smartphone
4. Timbratura automatica

### Visualizzare lo Storico

Nel menu principale, clicca su **"Storico"** per accedere alla tua cronologia completa:

#### Vista Timbrature
- Elenco di tutte le entrate/uscite
- Dettagli: data, ora, tipo badge utilizzato
- Badge colorati per distinguere entrate (verde) e uscite (rosse)

#### Vista Sessioni
- Sessioni di lavoro giornaliere
- Orario entrata e uscita
- Durata totale della giornata
- Stato sessione (In Corso/Completata)

#### Filtri Disponibili
- **Data Inizio:** Filtra da una data specifica
- **Data Fine:** Filtra fino a una data specifica
- **Pulsanti:** "Applica" per confermare, "Reset" per pulire i filtri

#### Statistiche Personali
- **Ore Totali:** Totale ore lavorate nel periodo
- **Media Giornaliera:** Ore medie per giorno lavorato
- **Giorni Lavorati:** Numero totale di giorni con timbrature
- **Timbrature Totali:** Numero complessivo di entrate/uscite

#### Grafici
1. **Grafico Ore Lavorate:** Andamento ore giornaliere (ultime 2 settimane)
2. **Grafico Entrate vs Uscite:** Confronto tipologie timbrature

### Scaricare il Badge QR

1. Dalla dashboard, clicca su "Scarica Badge QR"
2. Il file PNG viene scaricato automaticamente
3. Puoi stampare il badge o tenerlo sul telefono
4. Usa questo badge con lo scanner QR per timbrare

---

## Guida per Manager

### Dashboard Manager

Come manager, hai accesso a:

#### Statistiche Team
- **Dipendenti Totali:** Numero di persone nel tuo team
- **Presenti Oggi:** Chi è attualmente in sede
- **Ore Lavorate (Settimana):** Totale ore settimanali del team
- **Media per Dipendente:** Ore medie per persona

#### Visualizzazione Presenze
Due sezioni distinte:
- **Presenti in Sede:** Lista dipendenti attualmente al lavoro con orario di entrata
- **Non in Sede:** Lista dipendenti non presenti

Ogni dipendente è mostrato con:
- Avatar con iniziali
- Nome completo
- Stato e orario (se presente)

#### Grafici Team
1. **Timbrature per Dipendente (Settimana):** Grafico a linee che mostra le timbrature di ogni dipendente
2. **Distribuzione Orari di Entrata:** Grafico a barre con fascia oraria ingresso

#### Timbrature Recenti
Cronologia delle ultime 10 timbrature del team con:
- Nome dipendente
- Tipo (Entrata/Uscita)
- Orario

#### Membri del Team
Griglia con tutti i membri del reparto mostrando:
- Avatar colorato
- Nome completo
- Ruolo
- Email

### Monitoraggio Team

**Utilizzo Consigliato:**
1. Controlla ogni mattina chi è presente tramite la sezione "Presenti in Sede"
2. Monitora le ore lavorate settimanali nella statistica dedicata
3. Usa il grafico "Distribuzione Orari di Entrata" per identificare pattern
4. Verifica le timbrature recenti per anomalie o dimenticanze

---

## Guida per Amministratori

### Dashboard Admin

Come amministratore hai accesso completo al sistema:

#### Statistiche Globali
- **Utenti Totali:** Numero complessivo utenti nel sistema
- **Reparti Attivi:** Numero di reparti configurati
- **Timbrature Oggi:** Totale timbrature giornaliere
- **Dipendenti Presenti:** Numero di dipendenti attualmente in sede

#### Grafici Amministrativi
1. **Presenze Oggi:** Grafico a torta (Presenti vs Assenti)
2. **Timbrature per Reparto:** Grafico a barre con confronto reparti
3. **Timbrature Ultime 2 Settimane:** Andamento temporale

---

### Gestione Utenti

Accedi da menu **"Utenti"**

#### Creare Nuovo Utente
1. Clicca su "Nuovo Utente"
2. Compila il form:
   - **Nome Completo:** Nome e cognome dipendente
   - **Username:** Nome utente per login (univoco)
   - **Password:** Password iniziale
   - **Email:** Indirizzo email aziendale
   - **Ruolo:** Admin/Manager/Employee
   - **Reparto:** Seleziona dalla lista (opzionale per Admin)
3. Clicca "Salva"
4. Il sistema genera automaticamente un badge virtuale

#### Modificare Utente
1. Clicca su "Modifica" nella card dell'utente
2. Aggiorna i campi necessari
3. **Nota:** Se vuoi cambiare la password, inseriscine una nuova, altrimenti lascia vuoto
4. Clicca "Salva"

#### Eliminare Utente
1. Clicca su "Elimina" nella card dell'utente
2. Conferma l'operazione
3. **Attenzione:** L'eliminazione rimuove anche tutte le timbrature associate

#### Scaricare Badge Utente
1. Ogni card utente ha il pulsante "Scarica Badge"
2. Clicca per scaricare il QR code PNG
3. Stampalo e consegnalo al dipendente

#### Card Utente - Informazioni Visualizzate
- Avatar con iniziali
- Nome completo
- Username
- Email
- Ruolo
- Reparto di appartenenza
- Badge Code (codice univoco)

---

### Gestione Reparti

Accedi da menu **"Reparti"**

#### Creare Nuovo Reparto
1. Clicca su "Nuovo Reparto"
2. Compila:
   - **Nome:** Nome del reparto (es. "Produzione", "Amministrazione")
   - **Manager:** Seleziona un utente con ruolo Manager dalla lista
3. Clicca "Salva"

#### Modificare Reparto
1. Clicca su "Modifica" nella card del reparto
2. Aggiorna nome o manager
3. Clicca "Salva"

#### Eliminare Reparto
1. Clicca su "Elimina"
2. Conferma
3. **Nota:** Gli utenti del reparto NON vengono eliminati, ma il loro campo reparto viene impostato a null

#### Card Reparto - Informazioni
- Nome reparto
- Manager assegnato
- Numero di dipendenti nel reparto

---

### Visualizzazione Timbrature

Accedi da menu **"Timbrature"**

#### Panoramica Timbrature
Visualizza tutte le timbrature del sistema con:
- Nome dipendente
- Data e ora
- Tipo (Entrata/Uscita)
- Tipo badge usato (Virtual/Physical/QR/NFC)
- Codice badge

#### Filtri Disponibili
1. **Cerca Dipendente:** Filtra per nome
2. **Data Inizio:** Filtra da data specifica
3. **Data Fine:** Filtra fino a data specifica
4. **Tipo Timbratura:** Filtra solo entrate o solo uscite

**Azioni:**
- **Applica:** Conferma filtri
- **Reset:** Rimuovi tutti i filtri
- **Esporta CSV:** Scarica tutte le timbrature filtrate in formato CSV

#### Export CSV
Il file CSV include le colonne:
- Data/Ora
- Dipendente
- Tipo
- Badge Type
- Badge Code

Utile per:
- Elaborazioni paghe
- Report mensili
- Analisi presenze
- Backup dati

---

## Modalità di Timbratura

Il sistema SmartTimbra supporta 3 modalità di timbratura:

### 1. Badge Virtuale (Self-Service)

**Quando Usare:**
- Dipendente al proprio computer
- Lavoro da remoto (se abilitato)
- Timbratura autonoma

**Come Funziona:**
1. Il dipendente accede alla propria dashboard
2. Clicca su "Timbra Entrata" o "Timbra Uscita"
3. Sistema registra con badge virtuale

**Vantaggi:**
- Veloce e immediato
- Non serve hardware aggiuntivo
- Accessibile ovunque con internet

**Svantaggi:**
- Richiede che il dipendente faccia login
- Meno adatto per ingressi fisici controllati

---

### 2. Scanner QR Code (Reader Mode)

**Quando Usare:**
- Ingresso ufficio con tablet/smartphone
- Punti di accesso multipli
- Ambiente con illuminazione

**Come Funziona:**
1. Tablet/smartphone posizionato all'ingresso con SmartTimbra aperto
2. Modalità "Lettore" attiva con scanner QR
3. Dipendente inquadra il proprio badge QR (stampato o su telefono)
4. Sistema determina automaticamente se è entrata o uscita
5. Conferma visiva immediata

**Setup:**
1. Apri SmartTimbra su tablet
2. Fai login con account dedicato (employee/manager/admin)
3. Vai su "Lettore" dal menu
4. Seleziona modalità "QR Code"
5. Concedi permessi fotocamera se richiesto
6. Seleziona fotocamera (frontale/posteriore)
7. Lascia in modalità scanning

**Vantaggi:**
- Non serve login per ogni dipendente
- Veloce (1-2 secondi)
- Riconoscimento automatico entrata/uscita
- Funziona con badge stampato o digitale
- Prevenzione duplicati (60 secondi)

**Svantaggi:**
- Richiede buona illuminazione
- Necessita permesso fotocamera

---

### 3. Lettore NFC (Contactless)

**Quando Usare:**
- Ingressi ad alto traffico
- Badge fisici aziendali
- Ambiente professionale

**Come Funziona:**
1. Tablet Android con Chrome posizionato all'ingresso
2. Modalità "Lettore NFC" attiva
3. Dipendente avvicina badge fisico NFC
4. Sistema legge il chip, identifica dipendente
5. Registra automaticamente entrata o uscita
6. Feedback immediato

**Setup:**
1. **Requisiti:** Android 7+ con chip NFC, Chrome browser
2. Apri SmartTimbra su Chrome Android
3. Fai login
4. Vai su "Lettore"
5. Seleziona modalità "NFC"
6. Concedi permessi NFC se richiesto
7. Clicca "Avvia Scansione"

**Associare Badge Fisico:**
1. Admin accede a gestione utenti
2. Per ogni utente, associa il codice seriale NFC
3. Test: dipendente avvicina badge
4. Sistema riconosce e timbra

**Vantaggi:**
- Velocissimo (< 1 secondo)
- Non richiede inquadratura o posizionamento preciso
- Funziona al buio
- Badge robusti e durevoli
- Professionale

**Svantaggi:**
- Solo Chrome Android
- Richiede badge fisici NFC
- Costo iniziale badge

---

### Confronto Modalità

| Caratteristica | Badge Virtuale | Scanner QR | Lettore NFC |
|---------------|---------------|-----------|-------------|
| Velocità | Medio (3-5 sec) | Veloce (1-2 sec) | Molto Veloce (< 1 sec) |
| Costo Setup | Nessuno | Basso | Medio |
| Device Richiesto | Computer/Smartphone | Tablet/Smartphone | Android NFC |
| Praticità | Alta (self) | Alta | Molto Alta |
| Professionalità | Media | Alta | Molto Alta |
| Ingresso Controllato | No | Sì | Sì |
| Funziona Offline | No | No | No |

---

## FAQ

### Domande Generali

**Q: Posso timbrare più volte nello stesso minuto?**
A: No, il sistema previene timbrature duplicate entro 60 secondi.

**Q: Come fa il sistema a sapere se è entrata o uscita?**
A: Il sistema controlla se hai una sessione di lavoro aperta per oggi. Se non ce l'hai, registra un'entrata. Se ce l'hai, registra un'uscita.

**Q: Posso modificare una timbratura sbagliata?**
A: No, i dipendenti non possono modificare. Contatta il tuo manager o amministratore.

**Q: Cosa succede se dimentico di timbrare l'uscita?**
A: La sessione rimane aperta. Il giorno dopo, timbrandoentrata, si crea una nuova sessione. L'admin può vedere sessioni incomplete.

**Q: Posso avere sia badge QR che NFC?**
A: Sì, puoi usare entrambi. Il badge virtuale è sempre disponibile, e l'admin può associarti anche un badge NFC.

### Dipendenti

**Q: Ho perso il mio badge QR, posso scaricarne uno nuovo?**
A: Sì, dalla tua dashboard clicca "Scarica Badge QR". Il codice rimane lo stesso.

**Q: Posso timbrare da casa?**
A: Dipende dalla configurazione aziendale. La funzione badge virtuale funziona ovunque, ma potrebbero esserci policy aziendali.

**Q: Come vedo le mie ore totali del mese?**
A: Vai su "Storico", imposta i filtri data per il mese desiderato, e guarda la statistica "Ore Totali".

### Manager

**Q: Posso modificare le timbrature del mio team?**
A: No, solo gli amministratori possono accedere alle timbrature per modifiche. Puoi solo visualizzarle.

**Q: Come esporto i dati del mio team?**
A: Attualmente l'export è disponibile solo per gli amministratori dalla sezione "Timbrature".

### Amministratori

**Q: Come resetto la password di un utente?**
A: Vai in "Utenti", clicca "Modifica" sull'utente, inserisci la nuova password e salva.

**Q: Posso avere più amministratori?**
A: Sì, crea multipli utenti con ruolo "Admin".

**Q: Come associo un badge fisico NFC?**
A: Attualmente va fatto tramite API o database diretto. Feature UI in sviluppo.

**Q: I dati sono salvati in modo sicuro?**
A: Sì, le password sono criptate con BCrypt, JWT per autenticazione, e database MySQL con backup regolari.

**Q: Posso eliminare timbrature?**
A: Tecnicamente sì tramite database, ma non è raccomandato per integrità dati. Meglio contrassegnare come invalide.

---

## Best Practices

### Per Dipendenti
1. Scarica il badge QR e tienilo sempre disponibile (foto telefono o stampato)
2. Timbra appena arrivi/esci per massima precisione
3. Controlla settimanalmente il tuo storico per verificare tutto sia corretto
4. In caso di dimenticanza, avvisa subito il manager

### Per Manager
1. Controlla le presenze mattutine entro le 10:00
2. Verifica le timbrature incomplete a fine giornata
3. Analizza i pattern settimanali per ottimizzare turni
4. Comunica prontamente anomalie agli interessati

### Per Amministratori
1. Fai backup settimanale del database
2. Verifica periodicamente l'integrità dei dati
3. Mantieni aggiornati i reparti e i manager
4. Crea report mensili per direzione
5. Testa periodicamente tutte le modalità di timbratura
6. Mantieni documentati tutti i badge NFC assegnati

---

## Supporto

Per problemi tecnici o assistenza:
- Consulta prima questa guida e le FAQ
- Verifica che browser e device siano compatibili
- Contatta l'amministratore di sistema
- Per bug o suggerimenti, apri una issue sul repository GitHub

---

## Conclusioni

SmartTimbra è un sistema completo e flessibile che si adatta a diverse esigenze aziendali. La combinazione di tre modalità di timbratura garantisce massima praticità per ogni scenario operativo.

Per informazioni tecniche sull'installazione e configurazione, consulta `INSTALLATION.md` e `README.md`.

---

**Versione Guida:** 1.0
**Ultimo Aggiornamento:** 2025-10-27
**Sistema:** SmartTimbra v1.0
