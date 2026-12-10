# Qué hace cada archivo

Guía rápida, en palabras sencillas, de cada archivo de código del proyecto.

Para entenderla, piense en el sistema como **una tienda**:
- **Views** es el **mostrador**, donde está el cliente.
- **BLL** es el **encargado**, que revisa que todo esté bien.
- **DAL** es la **bodega**, donde se guardan las cosas.
- **DTO** son las **cajas** en las que viajan las cosas de un lado a otro.

```
SIGIVE/
├── Program.cs
├── SIGIVE.csproj / SIGIVE.slnx
├── Views/            ← mostrador (pantallas)
│   └── Controles/
├── BLL/              ← encargado (reglas)
├── DAL/              ← bodega (MySQL)
│   └── Interfaces/
├── DTO/              ← cajas (datos)
├── Excepciones/      ← avisos de problemas
├── Utilidades/       ← herramientas
├── database/         ← script de la base de datos
└── docs/             ← esta documentación
```

---

## 🚀 Inicio

| Archivo | Qué hace |
|---|---|
| `Program.cs` | Es el **botón de encendido**: abre el menú principal cuando se inicia el programa |

## 🖥️ Views: lo que ve el usuario

| Archivo | Qué hace |
|---|---|
| `FormPrincipal.cs` | El **menú** con botones para ir a Clientes, Productos, Ventas y Reportes. Al abrir, revisa que MySQL esté conectado |
| `FormClientes.cs` | Pantalla para **agregar, actualizar, eliminar y ver clientes** |
| `FormProductos.cs` | Pantalla para **agregar, actualizar, eliminar, buscar y ver productos** |
| `FormVentas.cs` | Pantalla para **hacer una venta**: elegir cliente, agregar productos y registrar. También permite **eliminar una venta registrada** |
| `FormReportes.cs` | Pantalla de **reportes**: tablas por pestaña, dashboard con gráficos y botones para exportar |
| `Mensajes.cs` | Muestra las **ventanitas de aviso** ("Guardado", "Revise los datos", "Error", "¿Está seguro?") |
| `Controles/GraficoBarras.cs` | **Dibuja los gráficos de barras** del dashboard con GDI+ |
| `*.Designer.cs` | Dicen **dónde está cada botón y cada caja de texto**. Visual Studio los escribe solo; no se editan a mano |
| `*.resx` | Guardan **recursos** de la pantalla (como imágenes). Visual Studio los crea solo |

## 🧠 BLL: el encargado que revisa las reglas

| Archivo | Qué hace | Reglas principales |
|---|---|---|
| `ClienteBLL.cs` | Valida y manda a guardar los clientes | Nombre obligatorio; correo válido y no repetido; no borrar si tiene ventas |
| `ProductoBLL.cs` | Valida y manda a guardar los productos; busca por nombre o código | Código y nombre obligatorios; código único (máx. 20 caracteres); precio y stock no negativos; no borrar si ya se vendió |
| `CategoriaBLL.cs` | Valida y manda a guardar las categorías | Nombre obligatorio y no repetido |
| `VentaBLL.cs` | **Arma la venta**: agrega y quita productos, calcula el total y la manda a guardar | Cantidad mayor a 0; no vender más que el stock; debe haber cliente y al menos un producto |
| `ReporteBLL.cs` | **Filtra, suma, agrupa y ordena** los datos para los reportes (LINQ, `Dictionary`, `SortedDictionary`, `HashSet`) | La fecha "Desde" no puede ser mayor que "Hasta" |

## 🗄️ DAL: la bodega (habla con MySQL)

| Archivo | Qué hace |
|---|---|
| `ConexionBD.cs` | Guarda **la dirección de la base de datos** (cadena de conexión), abre conexiones y convierte textos vacíos en `NULL` |
| `ClienteDAO.cs` | **Guarda, busca, cambia y borra clientes** en MySQL |
| `ProductoDAO.cs` | **Guarda, busca, cambia y borra productos** en MySQL |
| `CategoriaDAO.cs` | **Guarda y busca categorías** en MySQL |
| `VentaDAO.cs` | **Guarda la venta y baja el stock** en una transacción (si algo falla, **no guarda nada**). También **elimina una venta y devuelve el stock**, y lee ventas y detalles |
| `FabricaRepositorios.cs` | La **fábrica** (patrón Factory): entrega el DAO correcto a quien lo pida. Es el único lugar donde se crean los DAO |
| `Interfaces/IClienteRepositorio.cs` | **Contrato** (patrón Repositorio): lista lo que el repositorio de clientes debe saber hacer |
| `Interfaces/IProductoRepositorio.cs` | Contrato del repositorio de productos |
| `Interfaces/ICategoriaRepositorio.cs` | Contrato del repositorio de categorías |
| `Interfaces/IVentaRepositorio.cs` | Contrato del repositorio de ventas |

## 📦 DTO: las cajas que transportan datos

| Archivo | Qué hace |
|---|---|
| `Persona.cs` | **Molde general** (clase abstracta) de una persona: ID, nombre, teléfono y correo |
| `ClienteDTO.cs` | Los **datos de un cliente**. Hereda de `Persona` |
| `ProductoDTO.cs` | Los **datos de un producto**: código, nombre, precio, stock y categoría |
| `CategoriaDTO.cs` | Los **datos de una categoría** |
| `VentaDTO.cs` | Los **datos de una venta**: fecha, cliente, total y su lista de productos |
| `DetalleVentaDTO.cs` | **Una línea de la venta**: qué producto, cuántos y a qué precio |
| `ProductoVendidoDTO.cs` | Para reportes: **cuánto se vendió de un producto** |
| `ClienteReporteDTO.cs` | Para reportes: **cuánto ha comprado un cliente** |
| `ResumenVentasDTO.cs` | Para el dashboard: **los números grandes** (total vendido, promedio, etc.) |

## ⚠️ Excepciones: avisos de problemas

| Archivo | Qué hace |
|---|---|
| `ValidacionException.cs` | Aviso de que **el usuario escribió algo mal** (nombre vacío, precio negativo...) |
| `StockInsuficienteException.cs` | Aviso de que **no hay suficientes unidades** para vender |

## 🔧 Utilidades: herramientas de ayuda

| Archivo | Qué hace |
|---|---|
| `Logger.cs` | **Anota los errores inesperados** en `errores.log` (junto al `.exe`) para revisarlos después |
| `ExportadorExcel.cs` | **Convierte una tabla de la pantalla en un archivo Excel** (.xlsx) usando ClosedXML |
| `ExportadorPdf.cs` | **Convierte una tabla de la pantalla en un PDF** usando QuestPDF |

## 🧱 Otros archivos

| Archivo | Qué hace |
|---|---|
| `database/schema.sql` | **Crea la base de datos y sus tablas** e inserta datos de prueba |
| `SIGIVE.csproj` | **Configuración del proyecto**: versión de .NET, librerías (MySql.Data, ClosedXML, QuestPDF) y generación de la documentación XML |
| `SIGIVE.slnx` | El archivo que se **abre en Visual Studio** |
| `README.md` | **Presentación del proyecto** para quien lo vea en GitHub |
| `.gitignore` | Lista de archivos que **Git no debe subir** (carpetas `bin/` y `obj/`, `errores.log`...) |

---

## Ejemplo: qué pasa cuando alguien registra una venta

1. El usuario hace clic en "Registrar" en **`FormVentas`** (mostrador).
2. **`VentaBLL`** (encargado) revisa que haya un cliente y productos, y calcula el total.
3. **`VentaDAO`** (bodega) guarda la venta en MySQL y baja el stock, todo en una transacción.
4. Los datos viajan todo el camino dentro de un **`VentaDTO`** (caja).
5. Si algo sale mal, **`Mensajes`** muestra el aviso y **`Logger`** lo anota.

El paso a paso detallado está en [FLUJOS.md](FLUJOS.md).
