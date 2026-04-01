# Arquitectura

## Vision general

La solucion sigue una estructura MVVM orientada a mantener la UI desacoplada de la logica funcional.

## Capas

### `CyberArkCsvGenerator.App`

Responsabilidades:

- composicion de dependencias
- ventanas WPF
- recursos visuales
- viewmodels
- servicios de interaccion de UI

Piezas relevantes:

- `MainWindow.xaml`
- `PreviewWindow.xaml`
- `MainViewModel.cs`
- `PreviewWindowViewModel.cs`

### `CyberArkCsvGenerator.Application`

Responsabilidades:

- orquestacion de casos de uso
- generacion de cuentas
- exportacion CSV
- parsing manual de entrada

Servicios relevantes:

- `AccountGenerationService`
- `CyberArkCsvExportService`
- `ManualAssetEntryService`

### `CyberArkCsvGenerator.Domain`

Responsabilidades:

- modelos de negocio
- reglas de validacion
- contratos de datos internos

Tipos relevantes:

- `AccountTemplate`
- `AccountGroupTemplate`
- `GenerationRequest`
- `GenerationProfileOverride`
- `GeneratedAccountRow`
- `CyberArkExportProfile`

### `CyberArkCsvGenerator.Infrastructure`

Responsabilidades:

- importacion de `CSV/TXT`
- lectura del catalogo base
- persistencia segura con `DPAPI`

Servicios relevantes:

- `CsvAssetImportService`
- `JsonApplicationCatalogService`
- `ProtectedTemplateRepository`
- `ProtectedUserCatalogRepository`
- `DpapiProtectedStorageService`

## Persistencia y seguridad

Se usa almacenamiento local por usuario y cifrado con `DPAPI` para:

- plantillas
- safes personalizados
- plataformas personalizadas

La aplicacion no guarda:

- secretos reales
- credenciales CyberArk
- tokens PVWA

## Flujo interno simplificado

1. La UI recoge activos, ticket ITSM y plantilla.
2. `MainViewModel` construye un `GenerationRequest`.
3. `AccountGenerationService` genera filas de cuentas.
4. La preview permite revisar y editar.
5. `CyberArkCsvExportService` construye el CSV final con el perfil activo.

## Extension futura

La base ya esta preparada para:

- validacion online de `Safes` y plataformas
- integracion con PVWA
- catalogos corporativos remotos
- mas perfiles de exportacion
