# SmartTimbra - Guida Deployment Mobile (Android & iOS)
## Come Trasformare l'App React in App Mobile Nativa

---

## 📱 Risposta alla Tua Domanda

**"L'applicazione è pronta per essere distribuita su Android e iOS?"**

**Risposta**: ❌ **NO** - Servono configurazioni significative prima del deployment mobile.

**Stato Attuale**:
- ✅ Backend compatibile con mobile (REST API + JWT)
- ⚠️ Frontend parzialmente pronto (score: 6/10)
- ❌ **Nessuna configurazione mobile esistente**

---

## 🚨 Blockers Critici da Risolvere

### 1. API URL Hardcoded (CRITICO)
**File**: `badge-system-frontend/src/services/api.js` - Riga 5

**Problema**: L'URL API è hardcoded a `http://localhost:5000`
```javascript
const api = axios.create({
  baseURL: 'http://localhost:5000',  // ❌ Non funziona su mobile
});
```

**Fix**: Usare variabile d'ambiente
```javascript
const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5000',
});
```

### 2. Nessun Manifest PWA
Manca `public/manifest.json` per installazione app

### 3. Nessun Capacitor
Non ci sono configurazioni `capacitor.config.ts`, `android/`, `ios/`

### 4. CORS Limitato
Backend accetta solo `localhost:3000` e `localhost:5173`, non origini mobile

### 5. Responsive Limitata
Breakpoint solo a 768px e 1200px, manca 640px per mobile piccoli

---

## 🎯 Tre Opzioni di Deployment

### Opzione A: PWA (Progressive Web App)
**Tempo**: 2-3 giorni | **Costo**: $0 | **Difficoltà**: ⭐⭐

**Cosa Ottieni**:
- App installabile da browser (Chrome, Safari)
- Funziona su Android e iOS
- Nessun App Store necessario
- Aggiornamenti istantanei

**Limitazioni**:
- ❌ No push notifications su iOS
- ❌ No background NFC scanning
- ❌ Esperienza meno "nativa"
- ❌ Storage limitato (50MB su iOS)

**Quando Usare**: Demo rapide, MVP, proof of concept

---

### Opzione B: Capacitor (RACCOMANDATO) ⭐⭐⭐
**Tempo**: 10-15 giorni | **Costo**: $124 | **Difficoltà**: ⭐⭐⭐⭐

**Cosa Ottieni**:
- ✅ App nativa su Google Play Store
- ✅ App nativa su Apple App Store
- ✅ Push notifications (Android + iOS)
- ✅ NFC background scanning
- ✅ Biometric auth (fingerprint, FaceID)
- ✅ Filesystem illimitato
- ✅ Esperienza completamente nativa
- ✅ Stessa codebase React (no rewrite)

**Costi**:
- Google Play Developer: $25 (una tantum)
- Apple Developer Program: $99/anno

**Quando Usare**: Produzione enterprise, deployment ufficiale su store

---

### Opzione C: React Native
**Tempo**: 3-6 mesi | **Costo**: $10,000+ | **Difficoltà**: ⭐⭐⭐⭐⭐

**Cosa Richiede**:
- ❌ Rewrite COMPLETO di 77 componenti React
- ❌ CSS incompatibile (usare StyleSheet)
- ❌ Librerie web incompatibili (recharts, html5-qrcode)
- ❌ Routing completamente diverso
- ❌ Team deve imparare React Native

**Quando Usare**: Mai per questo progetto (non conviene)

---

## 🏆 RACCOMANDAZIONE: Capacitor

**Strategia Hybrid**:
1. Implementare **Capacitor** come soluzione principale
2. Mantenere compatibilità **PWA** come fallback (stesso codice)

**Benefici**:
- Distribuzione su App Store + Google Play
- Web app installabile via browser
- Massima flessibilità
- Funzionalità native complete

---

## 📝 Guida Passo-Passo - Capacitor

### FASE 1: Fix Frontend (CRITICO)

#### 1.1 Configurare API URL con Env Variable

**File**: `badge-system-frontend/src/services/api.js`

**Modifica Riga 5**:
```javascript
// PRIMA
const api = axios.create({
  baseURL: 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
  },
});

// DOPO
const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
  },
});
```

**Crea File**: `badge-system-frontend/.env.production`
```bash
# Production API endpoint
VITE_API_URL=https://tuodominio.com/api

# Oppure IP pubblico server
# VITE_API_URL=http://192.168.200.187:5000
```

**IMPORTANTE**: Sostituisci `tuodominio.com/api` con l'URL reale del tuo backend.

#### 1.2 Aggiungere Breakpoint Mobile

**File**: `badge-system-frontend/src/index.css`

**Aggiungi in fondo al file**:
```css
/* Mobile breakpoints for small screens */
@media (max-width: 640px) {
  /* Typography */
  h1 { font-size: 1.5rem; }
  h2 { font-size: 1.25rem; }

  /* Containers */
  .container {
    padding: 12px;
  }

  /* Tables - horizontal scroll */
  .table-responsive {
    overflow-x: auto;
    -webkit-overflow-scrolling: touch;
  }

  /* Forms */
  .form-group {
    margin-bottom: 12px;
  }

  /* Prevent iOS zoom on input focus */
  input, select, textarea {
    font-size: 16px;
  }

  /* Buttons - larger touch targets */
  button, .btn {
    min-height: 44px;
    min-width: 44px;
  }
}
```

#### 1.3 Fix Recharts per Mobile

**File**: Tutti i componenti con grafici (Dashboard.jsx, LeaveDashboard.jsx, etc.)

**Trova**:
```javascript
<ResponsiveContainer width="100%" height={300}>
  <BarChart data={data}>
```

**Modifica in**:
```javascript
<ResponsiveContainer width="100%" height={300} minWidth={300}>
  <BarChart data={data}>
```

**NOTA**: Aggiungi `minWidth={300}` a tutti i `<ResponsiveContainer>`

---

### FASE 2: Creare Manifest PWA

#### 2.1 Creare manifest.json

**File**: `badge-system-frontend/public/manifest.json` (nuovo file)

```json
{
  "name": "SmartTimbra - Sistema Badge Aziendale",
  "short_name": "SmartTimbra",
  "description": "Sistema di gestione timbrature e risorse aziendali",
  "start_url": "/",
  "display": "standalone",
  "background_color": "#ffffff",
  "theme_color": "#667eea",
  "orientation": "portrait-primary",
  "icons": [
    {
      "src": "/icons/icon-192x192.png",
      "sizes": "192x192",
      "type": "image/png",
      "purpose": "any maskable"
    },
    {
      "src": "/icons/icon-512x512.png",
      "sizes": "512x512",
      "type": "image/png",
      "purpose": "any maskable"
    }
  ],
  "categories": ["business", "productivity"]
}
```

#### 2.2 Aggiornare index.html

**File**: `badge-system-frontend/index.html`

**Aggiungi nel `<head>` (dopo il `<title>`)**:
```html
<!-- PWA Manifest -->
<link rel="manifest" href="/manifest.json">

<!-- iOS Meta Tags -->
<meta name="apple-mobile-web-app-capable" content="yes">
<meta name="apple-mobile-web-app-status-bar-style" content="black-translucent">
<meta name="apple-mobile-web-app-title" content="SmartTimbra">
<link rel="apple-touch-icon" href="/icons/icon-192x192.png">

<!-- Android Chrome -->
<meta name="mobile-web-app-capable" content="yes">
<meta name="theme-color" content="#667eea">
```

#### 2.3 Creare Icone App

**Serve**:
- Logo SmartTimbra 1024x1024 px in PNG

**Genera icone con online tool**:
1. Vai su https://realfavicongenerator.net/
2. Carica il logo 1024x1024
3. Scarica zip con tutte le dimensioni
4. Estrai in `badge-system-frontend/public/icons/`

**Oppure manualmente**:
Ridimensiona logo in:
- icon-72x72.png
- icon-96x96.png
- icon-128x128.png
- icon-144x144.png
- icon-152x152.png
- icon-192x192.png
- icon-384x384.png
- icon-512x512.png

Salva in: `badge-system-frontend/public/icons/`

---

### FASE 3: Installare Capacitor

**Terminal** (in `badge-system-frontend/`):

#### 3.1 Installare Dipendenze

```bash
cd badge-system-frontend

# Capacitor core
npm install @capacitor/core @capacitor/cli

# Piattaforme Android e iOS
npm install @capacitor/android @capacitor/ios

# Plugin utili
npm install @capacitor/app @capacitor/network @capacitor/preferences
npm install @capacitor/push-notifications @capacitor/local-notifications
```

#### 3.2 Inizializzare Capacitor

```bash
npx cap init
```

**Ti chiederà**:
- **App name**: `SmartTimbra`
- **App ID**: `com.tuaazienda.smarttimbra` (sostituisci `tuaazienda` con nome reale)
- **Web directory**: `dist`

**NOTA**: L'App ID deve essere formato reverse domain (es. `com.example.smarttimbra`)

Questo crea il file `capacitor.config.ts`

#### 3.3 Configurare capacitor.config.ts

**File**: `badge-system-frontend/capacitor.config.ts`

**Sostituisci tutto il contenuto con**:
```typescript
import { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'com.tuaazienda.smarttimbra',  // Sostituisci con tuo dominio
  appName: 'SmartTimbra',
  webDir: 'dist',
  bundledWebRuntime: false,
  server: {
    // IMPORTANTE: Permette connessione a API esterna
    allowNavigation: [
      'tuodominio.com',           // Sostituisci con tuo dominio
      '192.168.200.187'           // IP server API
    ],
    cleartext: true  // Permette HTTP (rimuovi in produzione se usi HTTPS)
  },
  plugins: {
    PushNotifications: {
      presentationOptions: ["badge", "sound", "alert"]
    }
  },
  android: {
    allowMixedContent: true,  // Solo se API è HTTP
    backgroundColor: "#ffffff"
  },
  ios: {
    contentInset: "always",
    backgroundColor: "#ffffff"
  }
};

export default config;
```

**NOTA**: Sostituisci `tuodominio.com` e `tuaazienda` con i tuoi valori reali.

#### 3.4 Build e Aggiungere Piattaforme

```bash
# Build React app
npm run build

# Copia build in Capacitor
npx cap sync

# Aggiungi Android
npx cap add android

# Aggiungi iOS (solo se hai macOS con Xcode)
npx cap add ios
```

**Output**:
- Crea directory `android/` con progetto Android Studio
- Crea directory `ios/` con progetto Xcode (solo macOS)

---

### FASE 4: Configurare Backend

#### 4.1 Aggiornare CORS

**File**: `BadgeSystem.API/appsettings.Development.json`

**Trova**:
```json
"AllowedOrigins": [
  "http://localhost:3000",
  "http://localhost:5173"
]
```

**Modifica in**:
```json
"AllowedOrigins": [
  "http://localhost:3000",
  "http://localhost:5173",
  "capacitor://localhost",
  "http://localhost",
  "ionic://localhost",
  "https://tuodominio.com"
]
```

**NOTA**: Aggiungi il tuo dominio reale nell'ultimo elemento.

#### 4.2 Configurare HTTPS (OBBLIGATORIO per iOS)

Apple richiede HTTPS per tutte le API. Hai 2 opzioni:

**Opzione A - Certificato Let's Encrypt (Gratuito, Raccomandato)**

Sul server Linux con Nginx:
```bash
sudo certbot --nginx -d api.tuodominio.com
```

**Opzione B - Certificato Self-Signed (Solo Development)**

```bash
cd BadgeSystem.API
dotnet dev-certs https --trust
```

**File**: `BadgeSystem.API/appsettings.json`

**Aggiungi**:
```json
{
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://0.0.0.0:5000"
      },
      "Https": {
        "Url": "https://0.0.0.0:5001",
        "Certificate": {
          "Path": "/path/to/certificate.pfx",
          "Password": "your-password"
        }
      }
    }
  }
}
```

**IMPORTANTE**: Senza HTTPS, l'app iOS non si connetterà al backend.

---

### FASE 5: Build Android

#### 5.1 Prerequisiti

- **Android Studio** installato (scarica da https://developer.android.com/studio)
- **Android SDK** (incluso in Android Studio)

#### 5.2 Aprire Progetto in Android Studio

**Terminal**:
```bash
cd badge-system-frontend
npx cap open android
```

Si apre Android Studio con il progetto.

#### 5.3 Configurare Firma Digitale (Keystore)

**Crea keystore** (una tantum):
```bash
cd badge-system-frontend
keytool -genkey -v -keystore smarttimbra.keystore -alias smarttimbra -keyalg RSA -keysize 2048 -validity 10000
```

Ti chiederà:
- Password (salvala!)
- Nome, Organizzazione, Città, etc.

**File**: `badge-system-frontend/android/app/build.gradle`

**Trova la sezione `android {`** e aggiungi:
```gradle
android {
    signingConfigs {
        release {
            storeFile file("../../smarttimbra.keystore")
            storePassword "your-password"  // Sostituisci con password keystore
            keyAlias "smarttimbra"
            keyPassword "your-password"    // Sostituisci con password keystore
        }
    }

    buildTypes {
        release {
            signingConfig signingConfigs.release
            minifyEnabled false
            proguardFiles getDefaultProguardFile('proguard-android-optimize.txt'), 'proguard-rules.pro'
        }
    }
}
```

#### 5.4 Build APK di Test

**In Android Studio**:
1. Aspetta che Gradle finisca sync (barra in basso)
2. Clicca "Run" (▶️) o premi `Shift + F10`
3. Seleziona emulatore o device fisico connesso via USB

**Oppure da Terminal**:
```bash
cd badge-system-frontend/android
./gradlew assembleDebug
```

APK sarà in: `android/app/build/outputs/apk/debug/app-debug.apk`

#### 5.5 Build APK/AAB per Google Play Store

**APK** (per distribuzione diretta):
```bash
cd badge-system-frontend/android
./gradlew assembleRelease
```

Output: `android/app/build/outputs/apk/release/app-release.apk`

**AAB** (per Google Play Store, raccomandato):
```bash
cd badge-system-frontend/android
./gradlew bundleRelease
```

Output: `android/app/build/outputs/bundle/release/app-release.aab`

---

### FASE 6: Build iOS (solo macOS)

#### 6.1 Prerequisiti

- **macOS** (Ventura o superiore)
- **Xcode 15+** (scarica dall'App Store)
- **Apple Developer Account** (gratuito per testing, $99/anno per App Store)

#### 6.2 Installare CocoaPods

```bash
sudo gem install cocoapods
```

#### 6.3 Aprire Progetto in Xcode

**Terminal**:
```bash
cd badge-system-frontend

# Installa dipendenze iOS
cd ios/App
pod install
cd ../..

# Apri Xcode
npx cap open ios
```

#### 6.4 Configurare Signing

In Xcode:
1. Clicca su "App" nel navigatore a sinistra
2. Tab "Signing & Capabilities"
3. Seleziona il tuo "Team" (Apple Developer Account)
4. Xcode genera automaticamente "Provisioning Profile"

#### 6.5 Build su Device Fisico

1. Connetti iPhone via cavo
2. In alto a sinistra, seleziona il tuo iPhone come target
3. Clicca "Run" (▶️) o premi `Cmd + R`
4. Sul telefono: Settings → General → VPN & Device Management → Trust developer

#### 6.6 Build per App Store

1. In alto, seleziona "Any iOS Device (arm64)"
2. Menu: Product → Archive
3. Aspetta build (5-10 minuti)
4. Si apre Organizer
5. Clicca "Distribute App"
6. Seleziona "App Store Connect"
7. Upload su TestFlight

**NOTA**: Richiede Apple Developer Program attivo ($99/anno)

---

### FASE 7: Pubblicare su Store

#### 7.1 Google Play Console

**Prerequisiti**:
- Account Google Play Developer ($25 una tantum)
- file `app-release.aab` dalla FASE 5.5

**Steps**:
1. Vai su https://play.google.com/console
2. Clicca "Crea app"
3. Compila:
   - Nome: SmartTimbra
   - Lingua predefinita: Italiano
   - App o gioco: App
   - Gratuita o a pagamento: Gratuita
4. Sezione "Dashboard" → "Store listing":
   - Breve descrizione (80 char max)
   - Descrizione completa
   - Screenshot (min 2, formato PNG o JPEG)
   - Icona app (512x512 PNG)
   - Feature graphic (1024x500 PNG)
5. Sezione "Produzione" → "Crea nuova release"
6. Upload `app-release.aab`
7. Compila "Privacy policy" (serve URL)
8. Invia per revisione (1-7 giorni)

#### 7.2 Apple App Store Connect

**Prerequisiti**:
- Apple Developer Program ($99/anno)
- file `.ipa` dalla FASE 6.6

**Steps**:
1. Vai su https://appstoreconnect.apple.com
2. Clicca "My Apps" → "+"
3. Compila:
   - Nome: SmartTimbra
   - Lingua principale: Italiano
   - Bundle ID: com.tuaazienda.smarttimbra
   - SKU: smarttimbra
4. Sezione "App Information":
   - Categoria: Business
   - Sottotitolo (30 char)
   - URL supporto
   - URL privacy policy
5. Sezione "Prezzi e disponibilità":
   - Prezzo: Gratuita
6. Versione "1.0 - Preparazione per l'invio":
   - Screenshot (min 2 per 6.5", 5.5", 12.9" iPad)
   - Descrizione
   - Keyword
   - Note sulla versione
   - Build (seleziona dalla FASE 6.6)
7. Sezione "Privacy dell'app" (dati raccolti)
8. Invia per revisione (1-3 giorni generalmente)

---

## 📊 Checklist Completa

### Frontend
- [ ] API URL configurata con `import.meta.env.VITE_API_URL`
- [ ] File `.env.production` creato con URL backend
- [ ] Breakpoint CSS a 640px aggiunto
- [ ] Recharts con prop `minWidth={300}`
- [ ] `manifest.json` creato
- [ ] Icons 192x192 e 512x512 generate
- [ ] `index.html` aggiornato con meta tag PWA
- [ ] Build production testata (`npm run build`)

### Capacitor
- [ ] Capacitor installato (`@capacitor/core`, `@capacitor/cli`)
- [ ] Piattaforme aggiunte (`@capacitor/android`, `@capacitor/ios`)
- [ ] `capacitor.config.ts` configurato con URL corretti
- [ ] `npx cap sync` eseguito
- [ ] Directory `android/` e `ios/` create

### Backend
- [ ] CORS aggiornato con `capacitor://localhost`
- [ ] HTTPS configurato (certificato SSL)
- [ ] Backend accessibile da internet (no localhost)
- [ ] Database accessibile (192.168.200.187)

### Android
- [ ] Android Studio installato
- [ ] Keystore creato (`smarttimbra.keystore`)
- [ ] `build.gradle` configurato con signing
- [ ] APK debug testato su emulatore/device
- [ ] AAB release generato per Play Store

### iOS (se applicabile)
- [ ] macOS con Xcode 15+
- [ ] CocoaPods installato
- [ ] Apple Developer Account configurato
- [ ] Signing configurato in Xcode
- [ ] App testata su iPhone fisico
- [ ] Archive creato per App Store

### Store Listing
- [ ] Google Play Developer account ($25)
- [ ] Apple Developer Program ($99/anno)
- [ ] Screenshot preparati (min 2 per piattaforma)
- [ ] Descrizione app scritta
- [ ] Privacy policy URL disponibile
- [ ] Support URL/email disponibile
- [ ] Feature graphic 1024x500 (Android)
- [ ] App icon 512x512 (Android) e 1024x1024 (iOS)

---

## ⏱️ Timeline e Costi

### Opzione PWA (Minimal)
**Tempo**: 2-3 giorni
**Costo**: $0
**Fasi**: 1, 2

### Opzione Capacitor (Full)
**Tempo**: 10-15 giorni
**Costo**: $124
- Google Play: $25 (una tantum)
- Apple Developer: $99/anno
- Certificato SSL: $0 (Let's Encrypt)

**Fasi**: 1, 2, 3, 4, 5, 6, 7

---

## 🎯 Primi Passi Immediati

**Inizia da qui** (30 minuti):

1. **Fix API URL** (CRITICO):
   ```bash
   cd badge-system-frontend
   # Modifica src/services/api.js riga 5
   # Crea .env.production
   ```

2. **Test Build**:
   ```bash
   npm run build
   # Verifica che funzioni senza errori
   ```

3. **Decisione Strategia**:
   - PWA: Continua con FASE 2
   - Capacitor: Continua con FASE 3

---

## 🔗 Risorse Utili

**Documentazione**:
- Capacitor: https://capacitorjs.com/docs
- PWA: https://web.dev/progressive-web-apps/
- Android Studio: https://developer.android.com/studio
- Xcode: https://developer.apple.com/xcode/

**Tools Online**:
- Icon generator: https://realfavicongenerator.net/
- Manifest generator: https://www.simicart.com/manifest-generator.html/
- Image resizer: https://bulkresizephotos.com/

**Store Consoles**:
- Google Play: https://play.google.com/console
- App Store Connect: https://appstoreconnect.apple.com
- Firebase (push): https://console.firebase.google.com

**Testing**:
- Android Emulator: Incluso in Android Studio
- iOS Simulator: Incluso in Xcode
- BrowserStack (device cloud): https://www.browserstack.com

---

## ❓ FAQ

**Q: Posso testare senza account developer?**
A: Sì! Puoi testare su emulatori gratuitamente. Per device fisici:
- Android: Gratuito (USB debugging)
- iOS: Gratuito (Apple ID free tier)

**Q: Devo avere macOS per iOS?**
A: Sì, Xcode funziona solo su macOS. Alternativa: Servizi cloud come MacStadium ($50/mese)

**Q: Quanto tempo per approvazione store?**
A:
- Google Play: 1-7 giorni (media 2 giorni)
- Apple App Store: 1-3 giorni (media 24 ore)

**Q: Posso aggiornare l'app dopo pubblicazione?**
A: Sì! Modifica codice, rebuild, risubmit su store. Gli utenti ricevono aggiornamento automatico.

**Q: L'app funziona offline?**
A: Parzialmente. Dati in cache sì, ma API calls necessitano internet. Per supporto offline completo serve Service Worker aggiuntivo.

**Q: Devo pagare ogni anno?**
A:
- Google Play: $25 una tantum (per sempre)
- Apple: $99/anno (rinnovo annuale)

---

## ✅ Riepilogo

**Stato Attuale**: ❌ Non pronto per mobile

**Blockers Critici**:
1. API URL hardcoded
2. Nessuna configurazione mobile

**Raccomandazione**: Capacitor + PWA fallback

**Tempo Totale**: 10-15 giorni

**Prossimo Passo**: Fix API URL configuration → Test build → Installare Capacitor

**Budget Necessario**: $124 ($25 Google Play + $99 Apple Developer)

---

**Domande?** Rivedi le sezioni specifiche o consulta la documentazione ufficiale nei link sopra.

**Pronto per iniziare?** Parti dalla **FASE 1** e segui passo-passo!
