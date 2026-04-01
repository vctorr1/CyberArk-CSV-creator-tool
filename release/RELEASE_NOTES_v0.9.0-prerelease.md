# Release v0.9.0-prerelease

## Enfoque

Prerelease operativa de escritorio para Windows 11 orientada a uso corporativo.

## Incluye

- Importacion de activos desde `CSV`, `TXT` o entrada manual.
- Generacion de cuentas CyberArk por plantilla.
- Safes y plataformas personalizados cifrados por usuario.
- Preview editable antes de exportar.
- Exportacion CSV con `AccountDescription` obligatorio.
- Plantillas por grupo con `Safe` y `Platform ID` especificos.
- Tema oscuro por defecto.

## Paquetes

- `standalone-win11`
  Recomendada para despliegue en portatil corporativo sin depender de runtime instalado.
- `lightweight-win11`
  Recomendada cuando el runtime .NET ya esta presente y se prioriza tamano reducido.

## Limitaciones

- No hay conexion directa con PVWA en esta version.
- No valida online `Safes` o plataformas.
