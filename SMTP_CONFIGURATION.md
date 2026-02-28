# Configurazione SMTP per Notifiche Email DPI

## Panoramica

Il sistema SmartTimbra utilizza le email per inviare notifiche automatiche relative ai DPI (Dispositivi di Protezione Individuale):

- ⚠️ **Scadenze DPI**: Avviso 14 e 7 giorni prima della scadenza
- 📋 **Richieste DPI**: Notifica manager per nuove richieste
- ✅ **Approvazioni**: Notifica dipendente quando la richiesta è approvata
- ❌ **Rifiuti**: Notifica dipendente quando la richiesta è rifiutata
- 🚨 **Scorte Basse**: Alert manager quando le scorte raggiungono il livello minimo
- 📝 **Form Taglie**: Notifica manager quando un dipendente completa il form taglie

## Configurazione

### 1. File di Configurazione

Le impostazioni SMTP vanno inserite in `appsettings.Development.json` (per sviluppo) o `appsettings.json` (per produzione):

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": "587",
    "UseSsl": "true",
    "Username": "your-email@example.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@smarttimbra.com",
    "FromName": "SmartTimbra DPI System"
  }
}
```

### 2. Provider SMTP Supportati

#### Gmail

```json
{
  "SmtpServer": "smtp.gmail.com",
  "SmtpPort": "587",
  "UseSsl": "true",
  "Username": "your-gmail@gmail.com",
  "Password": "app-specific-password"
}
```

**Nota**: Per Gmail è necessario:
1. Abilitare l'autenticazione a due fattori
2. Generare una "App Password" specifica da [myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords)

#### Outlook / Office 365

```json
{
  "SmtpServer": "smtp.office365.com",
  "SmtpPort": "587",
  "UseSsl": "true",
  "Username": "your-email@outlook.com",
  "Password": "your-password"
}
```

#### Server SMTP Aziendale

```json
{
  "SmtpServer": "smtp.your-company.com",
  "SmtpPort": "25",
  "UseSsl": "false",
  "Username": "smtp-user",
  "Password": "smtp-password"
}
```

**Nota**: Porta 25 per server interni non SSL, porta 587 per TLS, porta 465 per SSL

#### Servizi SMTP Dedicati (SendGrid, Mailgun, etc.)

**SendGrid**:
```json
{
  "SmtpServer": "smtp.sendgrid.net",
  "SmtpPort": "587",
  "UseSsl": "true",
  "Username": "apikey",
  "Password": "your-sendgrid-api-key"
}
```

**Mailgun**:
```json
{
  "SmtpServer": "smtp.mailgun.org",
  "SmtpPort": "587",
  "UseSsl": "true",
  "Username": "postmaster@your-domain.mailgun.org",
  "Password": "your-mailgun-smtp-password"
}
```

### 3. Parametri di Configurazione

| Parametro | Descrizione | Esempio |
|-----------|-------------|---------|
| `SmtpServer` | Indirizzo del server SMTP | `smtp.gmail.com` |
| `SmtpPort` | Porta del server SMTP | `587` (TLS), `465` (SSL), `25` (non SSL) |
| `UseSsl` | Abilita SSL/TLS | `true` o `false` |
| `Username` | Username per autenticazione SMTP | `your-email@example.com` |
| `Password` | Password per autenticazione SMTP | `your-password` |
| `FromEmail` | Email mittente (può essere diversa da Username) | `noreply@smarttimbra.com` |
| `FromName` | Nome visualizzato del mittente | `SmartTimbra DPI System` |

## Test della Configurazione

### 1. Verifica Configurazione

Il sistema tenterà di inviare email solo se le configurazioni sono presenti. Se mancano, verrà loggato un warning e l'email sarà saltata senza bloccare il sistema.

### 2. Test Manuale

Per testare la configurazione email:

1. Avviare il backend: `dotnet run` (in `BadgeSystem.API`)
2. Creare un DPI con data di scadenza vicina (7 giorni)
3. Attendere che il job `PPEExpiryNotificationJob` esegua (ore 9:00 AM) o triggerarlo manualmente
4. Verificare i log per confermare l'invio email

### 3. Verifica Logs

Nel file di log cercare righe simili a:

```
[Information] Email sent successfully to user@example.com
[Information] Expiry warning email sent to user@example.com for PPE SERIAL123
```

In caso di errori:

```
[Warning] Email settings not configured. Skipping email send.
[Error] Failed to send email to user@example.com: <error message>
```

## Job Automatici

Il sistema esegue questi job automatici tramite Hangfire:

### PPEExpiryNotificationJob
- **Frequenza**: Giornaliera (9:00 AM)
- **Funzione**: Controlla scadenze DPI e invia email di avviso
- **Soglie**: 14 giorni e 7 giorni prima della scadenza

### PPEInventoryAlertJob
- **Frequenza**: Giornaliera (10:00 AM)
- **Funzione**: Controlla scorte DPI e invia alert per scorte basse
- **Soglie**: MinimumStockLevel e ReorderPoint definiti per ogni PPEType

## Risoluzione Problemi

### Errore: "Unable to connect to SMTP server"

**Cause**:
- Server SMTP errato
- Porta bloccata da firewall
- Credenziali errate

**Soluzioni**:
1. Verificare che il server SMTP sia raggiungibile: `telnet smtp.gmail.com 587`
2. Controllare le credenziali
3. Verificare che la porta non sia bloccata dal firewall

### Errore: "Authentication failed"

**Cause**:
- Password errata
- Account richiede configurazioni speciali (es. App Password per Gmail)

**Soluzioni**:
1. Verificare username e password
2. Per Gmail, utilizzare una App Password invece della password normale
3. Per Outlook, verificare che l'account non richieda OAuth

### Email non ricevute ma log conferma invio

**Cause**:
- Email finita in spam
- Server SMTP richiede verifica dominio mittente (SPF, DKIM)

**Soluzioni**:
1. Controllare cartella spam
2. Configurare SPF/DKIM records per il dominio mittente
3. Usare un servizio SMTP dedicato (SendGrid, Mailgun)

## Sicurezza

### Protezione Password

**NON inserire mai password in chiaro in appsettings.json in produzione!**

Opzioni sicure:

#### 1. User Secrets (Sviluppo)

```bash
cd BadgeSystem.API
dotnet user-secrets set "EmailSettings:Password" "your-password"
```

#### 2. Environment Variables (Produzione)

```bash
export EmailSettings__Password="your-password"
```

In Docker:
```yaml
environment:
  - EmailSettings__Password=your-password
```

#### 3. Azure Key Vault / AWS Secrets Manager

Configurare il provider di secrets nel `Program.cs`.

## Disabilitazione Email

Per disabilitare temporaneamente le email (es. in sviluppo):

**Opzione 1**: Rimuovere o commentare la sezione `EmailSettings` dall'appsettings.json

**Opzione 2**: Impostare SmtpServer a stringa vuota:
```json
{
  "EmailSettings": {
    "SmtpServer": "",
    ...
  }
}
```

Il sistema logg erà un warning ma continuerà a funzionare normalmente.

## Email Templates

Le email utilizzano template HTML già configurati nel codice con:
- Design responsive
- Stili inline per compatibilità client email
- Icone emoji per migliorare la leggibilità
- Colori condizionali basati su urgenza/tipo

Per personalizzare i template, modificare i metodi in `EmailNotificationService.cs`:
- `SendExpiryWarningEmailAsync()` - Email scadenze
- `GenerateRequestPendingEmail()` - Nuova richiesta (a manager)
- `GenerateRequestApprovedEmail()` - Richiesta approvata
- `GenerateRequestRejectedEmail()` - Richiesta rifiutata
- `GenerateRequestFulfilledEmail()` - Richiesta evasa
- `SendLowStockAlertEmailAsync()` - Alert scorte basse

## Supporto

Per problemi con la configurazione SMTP:

1. Verificare i log di sistema
2. Testare la connessione SMTP con tool esterni (telnet, SMTP tester online)
3. Consultare la documentazione del proprio provider SMTP
4. Verificare che le email utente siano correttamente configurate nel sistema

---

**Ultima modifica**: 2025-11-30
