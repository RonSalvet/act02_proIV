# act02_proIV — Patrones de diseño (Programación IV)

Solución de los tres casos de implementación en C# (.NET 8).

| Caso | Patrón | Tipo | Carpeta |
|---|---|---|---|
| 1. Configuración de la farmacia | Singleton | Creacional | `Caso1_Farmacia` |
| 2. Avisos del consultorio | Factory Method | Creacional | `Caso2_Consultorio` |
| 3. Stock de la ferretería | Observer | De comportamiento | `Caso3_Ferreteria` |

Cada caso tiene `Original` (código de la hoja de trabajo) y `Solucion`.

## Informe

El informe en formato APA 7 está en [`Informe/Informe_act02.pdf`](Informe/Informe_act02.pdf).

## Ejecutar

```bash
dotnet run --project Caso1_Farmacia/Solucion
dotnet run --project Caso2_Consultorio/Solucion
dotnet run --project Caso3_Ferreteria/Solucion
dotnet run --project Pruebas
```
