# Guida alle Modalità di Timbratura - SmartTimbra

Questo documento spiega in dettaglio come funzionano le **3 modalità di timbratura** disponibili nel sistema.

---

## 📱 Modalità 1: Badge Virtuale (SELF-SERVICE)

Il dipendente timbra autonomamente usando il proprio dispositivo.

### Come Funziona
1. Il dipendente fa **login** nell'app con le proprie credenziali
2. Nella dashboard vede il suo **stato corrente** (in sede / fuori sede)
3. Clicca sul pulsante:
   - 🟢 **"Timbra Entrata"** quando arriva
   - 🔴 **"Timbra Uscita"** quando esce
4. La timbratura viene registrata **immediatamente**

### Caratteristiche
- ✅ **Badge sempre disponibile**: il QR code è visualizzabile nell'app
- ✅ **Funziona ovunque**: da PC, tablet o smartphone
- ✅ **Nessun hardware richiesto**: solo internet
- ✅ **Protezione duplicati**: non puoi timbrare due volte in 60 secondi

### Esempio Pratico
```
Mario arriva in ufficio:
1. Apre l'app sul suo smartphone
2. Fa login (username: mario / password: xxx)
3. Clicca "Timbra Entrata"
4. ✓ Entrata registrata alle 08:30
```

### Tecnologia
- Badge code univoco per utente (es: `BADGE-A3F2C891`)
- Richiesta API: `POST /api/timeentries`
- Il sistema registra: userId, timestamp, badge type (Virtual)

---

## 📷 Modalità 2: Scanner QR Code (READER MODE)

Un dispositivo fisso legge i badge QR degli utenti.

### Come Funziona
1. Si posiziona un **dispositivo fisso** (tablet/PC) all'ingresso
2. Un operatore o sistema automatico apre l'app e clicca **"Modalità Lettore"**
3. Seleziona **"📷 QR Code"**
4. Clicca **"Avvia Scanner"** → la **webcam si attiva**
5. Il dipendente **mostra il suo badge virtuale** (QR code dallo smartphone)
6. Il sistema:
   - 📖 Legge il badge code dal QR
   - 🔍 Identifica l'utente
   - 🤖 **Determina automaticamente** se è entrata o uscita
   - ✅ Registra la timbratura

### Determinazione Automatica Entry/Exit
Il sistema controlla se l'utente ha una **sessione aperta oggi**:
- ❌ **Nessuna sessione aperta** → Registra **ENTRATA**
- ✅ **Sessione già aperta** → Registra **USCITA**

### Caratteristiche
- ✅ **Automatico**: non serve scegliere entry/exit
- ✅ **Veloce**: scansione in 1-2 secondi
- ✅ **Un dispositivo per tutti**: lettura centralizzata
- ✅ **Funziona con badge virtuali e badge cartacei con QR stampato**

### Esempio Pratico
```
Setup all'ingresso dell'ufficio:

MATTINA:
Mario arriva:
1. Mostra il suo QR code (dallo smartphone)
2. Il tablet all'ingresso lo scansiona
3. Sistema rileva: "Mario non ha sessione aperta"
4. ✓ ENTRATA registrata alle 08:30

SERA:
Mario esce:
1. Mostra di nuovo il suo QR code
2. Il tablet lo scansiona
3. Sistema rileva: "Mario ha sessione aperta dalle 08:30"
4. ✓ USCITA registrata alle 17:00
```

### Tecnologia
- **Libreria**: html5-qrcode (scansione tramite browser)
- **API**: `POST /api/timeentries/scan`
- **Badge Type**: "QRCode"
- Logica determinazione entry/exit nel backend

### Setup Dispositivo Lettore
```
1. Apri l'app in un browser moderno (Chrome/Edge/Firefox)
2. Login con qualsiasi utente autorizzato
3. Vai su "Modalità Lettore"
4. Seleziona "QR Code"
5. Concedi permessi alla webcam
6. Clicca "Avvia Scanner"
7. ✓ Il dispositivo è pronto come lettore
```

---

## 📱 Modalità 3: Lettore NFC (CONTACTLESS)

Un dispositivo con NFC legge badge fisici con chip.

### Come Funziona
1. Si usa un **tablet/smartphone Android con NFC**
2. Ai dipendenti vengono fornite **tessere fisiche** con chip NFC
3. L'operatore apre l'app e clicca **"Modalità Lettore"**
4. Seleziona **"📱 NFC"**
5. Clicca **"Avvia Lettore NFC"**
6. Il dipendente **avvicina la tessera** al dispositivo (retro del telefono/tablet)
7. Il sistema:
   - 📡 Legge l'UID del chip NFC
   - 🔍 Trova l'utente associato al badge
   - 🤖 **Determina automaticamente** entry/exit
   - ✅ Registra la timbratura

### Compatibilità NFC
- ⚠️ **Web NFC API** funziona solo su **Chrome per Android**
- ✅ Telefoni/tablet Android con NFC abilitato
- ❌ Non funziona su iOS, desktop, o altri browser

### Caratteristiche
- ✅ **Velocissimo**: tap & go in <1 secondo
- ✅ **Contactless**: basta avvicinare
- ✅ **Badge fisico robusto**: tessera tipo badge aziendale
- ✅ **Determinazione automatica** entry/exit
- ⚠️ Richiede hardware NFC

### Esempio Pratico
```
Setup con tablet Android all'ingresso:

L'azienda distribuisce badge NFC ai dipendenti:
- Mario riceve Badge NFC con UID: NFC-04:5A:2B:FA
- Badge associato all'utente Mario nel sistema

MATTINA:
Mario arriva:
1. Avvicina il badge al tablet
2. *Vibrazione/suono di conferma*
3. Sistema legge UID e trova Mario
4. Sistema rileva: "Mario non ha sessione aperta"
5. ✓ ENTRATA registrata alle 08:30

SERA:
Mario esce:
1. Avvicina di nuovo il badge
2. *Vibrazione/suono di conferma*
3. Sistema rileva: "Mario ha sessione aperta dalle 08:30"
4. ✓ USCITA registrata alle 17:00
```

### Tecnologia
- **API Web**: Web NFC (NDEFReader)
- **Badge**: Tag NFC compatibili (NFC Forum Type 2/4)
- **UID**: Identificativo univoco del chip
- **API Backend**: `POST /api/timeentries/scan`
- **Badge Type**: "NFC"

### Come Associare Badge NFC
Admin può associare badge fisici agli utenti:

```http
POST /api/badges/physical
{
  "userId": 5,
  "badgeCode": "NFC-04:5A:2B:FA"
}
```

Il sistema supporta:
- Badge NFC vuoti (usa solo l'UID)
- Badge NFC programmati con badge code custom

---

## 🔀 Confronto delle Modalità

| Caratteristica | Badge Virtuale | Scanner QR | Lettore NFC |
|----------------|----------------|------------|-------------|
| **Hardware** | Solo smartphone | Webcam | NFC Android |
| **Badge** | App | QR (app o carta) | Tessera NFC |
| **Velocità** | 2-3 sec | 1-2 sec | <1 sec |
| **Automazione Entry/Exit** | ❌ Manuale | ✅ Auto | ✅ Auto |
| **Costo** | Gratis | Webcam (~20€) | Tablet NFC (~150€) + Badge (~2€/cad) |
| **Compatibilità** | Tutti i device | Tutti i browser | Solo Chrome Android |
| **Setup** | Nessuno | Camera permission | NFC permission |
| **Uso tipico** | Lavoro remoto | Ingresso ufficio | Ingresso aziendale |

---

## 🎯 Scenari Consigliati

### Scenario 1: Piccola Azienda (5-20 dipendenti)
**Soluzione**: Badge Virtuale
- Costo zero
- Ognuno timbra dal proprio smartphone
- Ideale per team distribuiti o smart working

### Scenario 2: Ufficio Medio (20-100 dipendenti)
**Soluzione**: Scanner QR all'ingresso
- 1-2 tablet/PC fissi all'ingresso
- I dipendenti mostrano il QR dallo smartphone
- Chi non ha smartphone riceve badge cartaceo con QR stampato

### Scenario 3: Azienda Grande (100+ dipendenti)
**Soluzione**: Lettore NFC
- 2-3 tablet Android agli ingressi
- Badge NFC a tutti i dipendenti
- Timbratura velocissima nei picchi (entrata mattutina)

### Scenario 4: Ibrido (Consigliato)
**Soluzione**: Badge Virtuale + Scanner QR/NFC
- Badge virtuale per chi lavora da remoto
- Scanner fisico all'ingresso principale
- Massima flessibilità

---

## 🔧 API Backend - Logica Comune

Tutte le modalità usano la stessa logica di determinazione entry/exit:

```csharp
// TimeEntryService.cs
public async Task<TimeEntryDto?> ScanAndCreateTimeEntryAsync(
    string badgeCode,
    string badgeType,
    string? deviceInfo)
{
    // 1. Trova utente dal badge code (virtuale o fisico)
    var user = await FindUserByBadgeCode(badgeCode);

    // 2. Verifica timbrature duplicate (60 secondi)
    if (HasRecentEntry(user, 60)) return null;

    // 3. Determina automaticamente entry/exit
    var today = DateTime.UtcNow.Date;
    var openSession = await GetOpenSession(user, today);

    string entryType = openSession == null ? "Entry" : "Exit";

    // 4. Registra timbratura
    var timeEntry = new TimeEntry {
        UserId = user.Id,
        EntryType = entryType,  // Auto-determinato!
        BadgeType = badgeType,  // Virtual/QRCode/NFC
        BadgeCode = badgeCode,
        Timestamp = DateTime.UtcNow
    };

    // 5. Aggiorna WorkSession (calcola ore)
    await UpdateWorkSession(user, timeEntry);

    return timeEntry;
}
```

---

## ❓ FAQ

### Come fa il sistema a sapere se è entrata o uscita?
Controlla se hai una **WorkSession aperta oggi**:
- Se NON c'è sessione → **ENTRATA**
- Se C'È sessione aperta → **USCITA**

### Posso timbrare più volte per errore?
No, c'è una protezione di **60 secondi**. Devi aspettare almeno 1 minuto tra due timbrature.

### Cosa succede se dimentico di timbrare l'uscita?
La **sessione rimane aperta**. Il giorno dopo, la prima timbratura sarà una nuova entrata (nuova sessione).

### Il badge fisico NFC deve essere programmato?
No! Il sistema può usare direttamente l'**UID del chip** (identificativo hardware). Opzionalmente puoi programmare un badge code custom.

### Posso mixare le modalità?
Sì! Un dipendente può:
- Timbrare con badge virtuale da casa
- Usare lo scanner QR in ufficio
- Usare badge NFC all'ingresso

Tutte le timbrature finiscono nello stesso storico.

### Come associo un badge NFC a un utente?
L'**Admin** usa l'API:
```http
POST /api/badges/physical
{
  "userId": 123,
  "badgeCode": "NFC-04:5A:2B:FA"
}
```

Oppure tramite interfaccia admin (da implementare).

---

## 🚀 Quick Start

### Testare Badge Virtuale
```bash
1. Avvia backend e frontend
2. Login come "employee" / "employee123"
3. Clicca "Timbra Entrata"
4. ✓ Timbratura registrata!
```

### Testare Scanner QR
```bash
1. Login nell'app
2. Vai su "Modalità Lettore"
3. Seleziona "QR Code"
4. Clicca "Avvia Scanner"
5. Mostra il tuo badge virtuale alla webcam
6. ✓ Timbratura registrata automaticamente!
```

### Testare NFC (Solo Android)
```bash
1. Apri l'app su Chrome Android
2. Vai su "Modalità Lettore"
3. Seleziona "NFC"
4. Clicca "Avvia Lettore NFC"
5. Avvicina un tag NFC al telefono
6. ✓ Timbratura registrata!
```

---

## 📝 Note Importanti

### Permessi Browser
- **Webcam**: Richiede permesso camera per Scanner QR
- **NFC**: Richiede permesso NFC su Android

### Compatibilità
- **Scanner QR**: Chrome, Edge, Firefox, Safari (tutti i SO)
- **NFC**: Solo Chrome per Android (no iOS, no desktop)

### Sicurezza
- Ogni badge code è **univoco**
- Le timbrature sono **verificate server-side**
- Non puoi timbrare per altri (tranne in modalità lettore)

---

**SmartTimbra** - Timbratura Flessibile e Moderna 🚀
