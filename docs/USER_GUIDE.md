# Guia de uso

## Objetivo

Esta herramienta genera un CSV de alta para CyberArk a partir de una lista de activos y una plantilla de cuentas.

## Flujo recomendado

### 1. Entrada

En la pestana `Entrada`:

1. Rellena `Ticket ITSM / AccountDescription`.
2. Elige una de estas dos opciones:
   - `Cargar archivo CSV/TXT`
   - `Pegar lista manual`
3. Carga el archivo o pega una maquina por linea.
4. Pulsa `Cargar activos`.

Notas:

- El ticket ITSM es obligatorio.
- Ese mismo valor se aplicara a todas las filas generadas.
- El nombre del CSV exportado sera el ticket ITSM.

### 2. Preparacion de ejecucion

En el panel derecho de `Entrada`:

1. Selecciona la `Plantilla activa`.
2. Ajusta la `Plataforma final` si quieres sobrescribir la de la plantilla.
3. Ajusta `Safe global opcional` si quieres forzar el mismo safe para todos los grupos.
4. Usa `Forzar mismo numero de cuentas por grupo` si quieres una cantidad uniforme.
5. Usa los overrides avanzados solo si sabes exactamente que campo CyberArk necesitas forzar.

### 3. Plantillas

En la pestana `Plantillas` puedes:

- Crear una plantilla nueva.
- Eliminar una plantilla existente.
- Guardar plantillas de forma segura.
- Anadir grupos de cuentas.
- Ajustar:
  - nombre del grupo
  - safe del grupo
  - patron de usuario
  - patron de `AccountName`
  - numero de cuentas por activo
  - campos avanzados por grupo

Patrones soportados:

- `{asset}`
- `{group}`
- `{index}`
- `{platform}`

Ejemplos:

- `admin_{asset}_{index}`
- `svc_{group}_{asset}`
- `cuenta-{index}`

### 4. Catalogos

En la pestana `Catalogos` puedes mantener:

- `Safes` personalizados
- `Platform IDs` personalizados

Estos valores:

- aparecen en los combos de la aplicacion
- quedan desacoplados del catalogo base
- se guardan cifrados por usuario

### 5. Exportacion

En la pestana `Exportacion` puedes elegir que columnas opcionales quieres incluir en el CSV final.

Siempre obligatorias:

- `Address`
- `UserName`
- `PlatformID`
- `Safe`
- `AccountDescription`

`AccountName` es opcional.

### 6. Preview editable

Pulsa `Abrir preview editable` para revisar las filas generadas antes de exportar.

Desde la preview puedes:

- modificar campos principales
- revisar el ticket ITSM aplicado
- exportar el CSV final

## Buenas practicas de operacion

- Usa una plantilla por tecnologia o plataforma.
- Manten nombres de grupo cortos y claros.
- Evita usar overrides avanzados salvo necesidad puntual.
- Revisa siempre la preview antes de exportar.
- No almacenes secretos ni contrasenas reales en las plantillas.

## Donde se guardan los datos

Se guardan localmente por usuario:

- plantillas
- safes personalizados
- plataformas personalizadas

El almacenamiento esta protegido con `DPAPI`.
