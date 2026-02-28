# GenericForm Component

Componente form riutilizzabile che integra validazione, gestione errori, e layout consistente.

## Features

- ✅ Integrazione con `useFormState` hook per gestione stato
- ✅ Validazione automatica con feedback real-time
- ✅ Supporto per multipli tipi di campo (text, textarea, select, checkbox, date, number, etc.)
- ✅ Organizzazione in sezioni
- ✅ Loading e error states integrati
- ✅ Styling consistente e responsive
- ✅ Gestione submit con loading state

## Esempio Base

```jsx
import { GenericForm } from '../../components/Common';
import { useNavigate } from 'react-router-dom';
import hrApi from '../../services/hrApi';

function SimpleSiteForm() {
  const navigate = useNavigate();

  const fields = [
    {
      name: 'name',
      label: 'Nome Sede',
      type: 'text',
      required: true,
      placeholder: 'es: Sede Milano Centro'
    },
    {
      name: 'address',
      label: 'Indirizzo',
      type: 'textarea',
      required: true,
      rows: 3
    }
  ];

  const validationRules = {
    name: [
      { required: true, message: 'Nome sede obbligatorio' }
    ],
    address: [
      { required: true, message: 'Indirizzo obbligatorio' }
    ]
  };

  const handleSubmit = async (formData) => {
    await hrApi.createSite(formData);
    navigate('/hr/sites');
  };

  return (
    <GenericForm
      title="Nuova Sede"
      subtitle="Crea una nuova sede aziendale"
      fields={fields}
      validationRules={validationRules}
      onSubmit={handleSubmit}
      onCancel={() => navigate('/hr/sites')}
    />
  );
}
```

## Esempio con Sezioni

```jsx
const fields = [
  // Sezione 1
  {
    section: 'Informazioni Base',
    sectionIcon: '📋'
  },
  {
    name: 'name',
    label: 'Nome Sede',
    type: 'text',
    required: true
  },
  {
    name: 'code',
    label: 'Codice Sede',
    type: 'text',
    helpText: 'Codice identificativo opzionale'
  },

  // Sezione 2
  {
    section: 'Responsabile Sede',
    sectionIcon: '👤'
  },
  {
    name: 'siteManagerId',
    label: 'Site Manager',
    type: 'select',
    options: users.map(u => ({ value: u.id, label: u.fullName }))
  }
];
```

## Esempio Edit Mode con Fetch

```jsx
import { useParams } from 'react-router-dom';
import { useDataFetch } from '../../hooks/useDataFetch';

function EditSiteForm() {
  const { id } = useParams();
  const navigate = useNavigate();

  // Fetch existing data
  const { data: site, loading, error } = useDataFetch(
    () => hrApi.getSiteById(id),
    [id]
  );

  const fields = [
    { name: 'name', label: 'Nome Sede', type: 'text', required: true },
    { name: 'address', label: 'Indirizzo', type: 'textarea', required: true }
  ];

  const handleSubmit = async (formData) => {
    await hrApi.updateSite(id, formData);
    navigate('/hr/sites');
  };

  return (
    <GenericForm
      title="Modifica Sede"
      subtitle="Aggiorna informazioni sede aziendale"
      initialData={site}
      fields={fields}
      validationRules={validationRules}
      onSubmit={handleSubmit}
      onCancel={() => navigate('/hr/sites')}
      isEditMode={true}
      loading={loading}
      error={error}
      icon="✏️"
    />
  );
}
```

## Tipi di Campo Supportati

### Text Input
```jsx
{
  name: 'email',
  label: 'Email',
  type: 'email',
  placeholder: 'user@example.com',
  helpText: 'Email aziendale'
}
```

### Textarea
```jsx
{
  name: 'description',
  label: 'Descrizione',
  type: 'textarea',
  rows: 5,
  placeholder: 'Inserisci descrizione...'
}
```

### Select
```jsx
{
  name: 'department',
  label: 'Dipartimento',
  type: 'select',
  required: true,
  options: [
    { value: 1, label: 'IT' },
    { value: 2, label: 'HR' }
  ]
}
```

### Checkbox
```jsx
{
  name: 'isActive',
  label: 'Attivo',
  type: 'checkbox'
}
```

### Number
```jsx
{
  name: 'age',
  label: 'Età',
  type: 'number',
  min: 18,
  max: 100,
  step: 1
}
```

### Date
```jsx
{
  name: 'birthDate',
  label: 'Data di Nascita',
  type: 'date'
}
```

## Regole di Validazione

Usa il pattern di `createValidationRules` da `utils/validation.js`:

```jsx
import { createValidationRules } from '../../utils/validation';

const validationRules = createValidationRules({
  name: { required: true, minLength: 3 },
  email: { required: true, email: true },
  age: { required: true, min: 18, max: 100 },
  website: { url: true }
});
```

## Props API

| Prop | Type | Default | Description |
|------|------|---------|-------------|
| `title` | string | - | Titolo del form |
| `subtitle` | string | - | Sottotitolo del form |
| `initialData` | object | `{}` | Dati iniziali per edit mode |
| `fields` | array | `[]` | Configurazione campi |
| `onSubmit` | function | - | Handler submit (async) |
| `onCancel` | function | - | Handler cancel |
| `validationRules` | object | `{}` | Regole di validazione |
| `isEditMode` | boolean | `false` | Modalità edit |
| `loading` | boolean | `false` | Loading state per fetch |
| `error` | string | `null` | Errore fetch dati |
| `submitText` | string | auto | Testo personalizzato submit |
| `icon` | string | `'📝'` | Icona titolo |

## Field Configuration

```jsx
{
  name: 'fieldName',        // Required: Nome campo
  label: 'Field Label',     // Required: Label campo
  type: 'text',            // Tipo input
  required: false,         // Campo obbligatorio
  placeholder: '',         // Placeholder
  helpText: '',           // Testo di aiuto
  options: [],            // Opzioni per select
  rows: 3,               // Righe per textarea
  step: 1,               // Step per number
  min: 0,                // Min per number
  max: 100,              // Max per number
  className: '',         // Classe CSS custom
  section: 'Title',      // Inizio nuova sezione
  sectionIcon: '📋'      // Icona sezione
}
```

## Vantaggi

- **Riduzione codice**: Da ~300 linee a ~50 linee per form
- **Consistenza**: Layout e UX uniformi
- **Manutenibilità**: Modifiche centrali si propagano ovunque
- **Validazione**: Integrata e riutilizzabile
- **Accessibilità**: Label e error handling corretti
- **Responsive**: Mobile-friendly di default
