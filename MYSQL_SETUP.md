# MySQL Setup per SmartTimbra

## Stato Attuale

❌ MySQL **non è in esecuzione** sul sistema.

Errore rilevato: `Unable to connect to any of the specified MySQL hosts on localhost:3306`

---

## Opzioni di Installazione MySQL

### Opzione 1: XAMPP (Consigliata per Development)

**XAMPP** include MySQL + phpMyAdmin per gestione database via web.

1. **Download XAMPP:**
   - Vai su https://www.apachefriends.org/
   - Scarica XAMPP per Windows
   - Versione consigliata: 8.2.x (include MySQL 8.0)

2. **Installazione:**
   - Esegui installer XAMPP
   - Seleziona componenti: Apache, MySQL, phpMyAdmin
   - Installa in `C:\xampp` (default)

3. **Avvio MySQL:**
   - Apri XAMPP Control Panel
   - Clicca "Start" su MySQL
   - Verifica che MySQL mostri porta 3306 (verde)

4. **Verifica:**
   - Apri browser: http://localhost/phpmyadmin
   - Dovresti vedere phpMyAdmin
   - Password root default: **vuota** (nessuna password)

5. **Aggiorna appsettings.Development.json:**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=;"
     }
   }
   ```
   Nota: `Password=;` (vuota per XAMPP default)

---

### Opzione 2: MySQL Installer (Ufficiale)

**MySQL Community Server** è la distribuzione ufficiale standalone.

1. **Download:**
   - Vai su https://dev.mysql.com/downloads/mysql/
   - Scarica MySQL Community Server 8.0
   - Scegli "Windows (x86, 64-bit), ZIP Archive" o "MSI Installer"

2. **Installazione MSI:**
   - Esegui installer
   - Scegli "Developer Default" o "Server only"
   - Imposta password root (ricordala!)
   - Porta: 3306 (default)
   - Completa installazione

3. **Avvio MySQL (Windows Service):**
   ```bash
   # Verifica servizio
   sc query MySQL80

   # Avvia servizio
   net start MySQL80
   ```

4. **Verifica:**
   ```bash
   mysql -u root -p
   # Inserisci password impostata
   ```

5. **Aggiorna appsettings.Development.json:**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=BadgeSystemDB;User=root;Password=TUA_PASSWORD_QUI;"
     }
   }
   ```

---

### Opzione 3: MySQL Workbench + Server

**MySQL Workbench** include GUI per gestione + MySQL Server.

1. **Download:**
   - https://dev.mysql.com/downloads/workbench/
   - Scarica MySQL Installer (include Workbench + Server)

2. **Installazione:**
   - Esegui installer
   - Seleziona: MySQL Server + MySQL Workbench
   - Imposta password root
   - Porta: 3306

3. **Avvio:**
   - Apri MySQL Workbench
   - Connettiti a "Local instance MySQL"
   - Verifica connessione

---

## Dopo l'Installazione

Una volta installato e avviato MySQL:

### 1. Verifica MySQL in Esecuzione

```bash
# Windows - Verifica porta 3306 in ascolto
netstat -an | findstr "3306"

# Dovresti vedere:
# TCP    0.0.0.0:3306    0.0.0.0:0    LISTENING
```

### 2. Testa Connessione

```bash
# Con mysql client (se installato)
mysql -u root -p

# XAMPP
mysql -u root -h localhost

# MySQL Workbench
# Usa GUI per connettere
```

### 3. Applica Migration SmartTimbra

```bash
cd C:\Repos\SmartTimbra\BadgeSystem.API

# Verifica connection string in appsettings.Development.json
dotnet ef database update
```

Output atteso:
```
Build started...
Build succeeded.
Applying migration 'XXXXXX_AddHRModule'.
Done.
```

### 4. Verifica Database Creato

```bash
# Connetti a MySQL
mysql -u root -p

# Lista database
SHOW DATABASES;

# Dovresti vedere:
# BadgeSystemDB

# Usa database
USE BadgeSystemDB;

# Lista tabelle
SHOW TABLES;

# Dovresti vedere 20 tabelle:
# - 9 tabelle base (Users, Departments, TimeEntries, etc.)
# - 11 tabelle HR (HRSettings, WorkSchedule, Site, Vehicle, etc.)
```

### 5. Verifica Utenti di Test

```sql
USE BadgeSystemDB;

SELECT Id, Username, Role, Email FROM Users;

-- Output atteso:
-- | Id | Username | Role     | Email                    |
-- |----|----------|----------|--------------------------|
-- | 1  | admin    | Admin    | admin@badgesystem.com    |
-- | 2  | manager  | Manager  | manager@badgesystem.com  |
-- | 3  | employee | Employee | employee@badgesystem.com |
```

---

## Troubleshooting

### Errore: "Access denied for user 'root'"

La password in `appsettings.Development.json` non è corretta.

**Soluzione:**
- XAMPP: usa `Password=;` (vuota)
- MySQL Installer: usa la password impostata durante installazione
- Reset password se dimenticata

### Errore: "Unable to connect to MySQL hosts"

MySQL non è in esecuzione.

**Soluzione XAMPP:**
```bash
# Apri XAMPP Control Panel
# Clicca Start su MySQL
```

**Soluzione MySQL Service:**
```bash
net start MySQL80
```

### Porta 3306 già in uso

Un altro processo sta usando la porta MySQL.

**Soluzione:**
```bash
# Trova processo
netstat -ano | findstr "3306"

# Termina processo o cambia porta MySQL
```

### phpMyAdmin: Access Denied

**Soluzione XAMPP:**
- Verifica che MySQL sia started (verde)
- Usa username `root` senza password
- Se richiesta password, modifica `config.inc.php` in XAMPP

---

## Password Consigliate per Development

**XAMPP:**
```json
"Password": ""
```

**MySQL Installer:**
```json
"Password": "root"
```
o la password scelta durante installazione.

**Importante:** In produzione, usa password forti e sicure!

---

## Prossimi Passi Dopo Setup MySQL

1. ✅ MySQL installato e in esecuzione
2. ✅ Connection string configurata
3. ▶️ Applica migration: `dotnet ef database update`
4. ▶️ Avvia backend: `dotnet run`
5. ▶️ Testa API: http://localhost:5000

---

## Link Utili

- **XAMPP:** https://www.apachefriends.org/
- **MySQL Community Server:** https://dev.mysql.com/downloads/mysql/
- **MySQL Workbench:** https://dev.mysql.com/downloads/workbench/
- **phpMyAdmin Docs:** https://www.phpmyadmin.net/
- **MySQL Documentation:** https://dev.mysql.com/doc/

---

**Hai bisogno di aiuto?** Consulta `DEPLOYMENT_GUIDE.md` per istruzioni dettagliate complete.
