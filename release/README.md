# Release Packages 0.9.0-prerelease

## Paquetes

- `standalone-win11`
  Version autosuficiente para portatil corporativo Windows 11. No requiere runtime .NET instalado previamente.
- `lightweight-win11`
  Version ligera para equipos con runtime .NET Desktop ya disponible.

## Uso recomendado

- Usa `standalone-win11` para despliegue general en portatiles corporativos.
- Usa `lightweight-win11` cuando quieras un paquete mas pequeno y el entorno ya este estandarizado con .NET.

## Contenido esperado

Cada carpeta de release incluye:

- ejecutable principal
- `appsettings.json`
- dependencias necesarias para su modo de despliegue

## Notas

- Ambas builds estan pensadas para `win-x64`.
- La version `lightweight` depende del runtime de escritorio .NET para Windows.
