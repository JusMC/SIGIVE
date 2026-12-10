# Diagramas UML de SIGIVE

Los diagramas están hechos con [Mermaid](https://mermaid.js.org/): GitHub los dibuja automáticamente al abrir este archivo. En VS Code se ven con la extensión *Markdown Preview Mermaid Support*.

**Cómo leer las flechas:**

| Flecha | Significa | Ejemplo |
|---|---|---|
| `<\|--` (triángulo, línea continua) | **Herencia** ("es un") | `ClienteDTO` es una `Persona` |
| `<\|..` (triángulo, línea punteada) | **Implementa** una interfaz | `ProductoDAO` cumple `IProductoRepositorio` |
| `*--` (rombo relleno) | **Composición** ("está formado por") | Una `VentaDTO` está formada por sus detalles |
| `-->` | **Asociación / usa** | `ProductoBLL` usa `IProductoRepositorio` |
| `..>` | **Dependencia** (crea o usa de paso) | `FabricaRepositorios` crea `ProductoDAO` |

Los símbolos antes de cada miembro: `+` público, `-` privado, `#` protegido. *Cursiva* = abstracto.

---

## 1. Entidades (DTO)

Las clases que representan los datos del negocio.

```mermaid
classDiagram
    direction LR

    class Persona {
        <<abstract>>
        +int Id
        +string Nombre
        +string Telefono
        +string Correo
        #Persona()
        #Persona(id, nombre, telefono, correo)
        +ObtenerInformacion() string*
    }

    class ClienteDTO {
        +ClienteDTO()
        +ClienteDTO(id, nombre, telefono, correo)
        +ObtenerInformacion() string
        +ToString() string
    }

    class CategoriaDTO {
        +int Id
        +string Nombre
        +string Descripcion
    }

    class ProductoDTO {
        +string Codigo
        +string Nombre
        +string Descripcion
        +decimal Precio
        +int Stock
        +int CategoriaId
        +string CategoriaNombre
    }

    class VentaDTO {
        +int Id
        +DateTime Fecha
        +int ClienteId
        +string ClienteNombre
        +decimal Total
        +List~DetalleVentaDTO~ Detalles
    }

    class DetalleVentaDTO {
        +int Id
        +int VentaId
        +string ProductoCodigo
        +string ProductoNombre
        +int Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }

    Persona <|-- ClienteDTO : hereda
    VentaDTO "1" *-- "1..*" DetalleVentaDTO : contiene
    VentaDTO "0..*" --> "1" ClienteDTO : comprada por
    DetalleVentaDTO "0..*" --> "1" ProductoDTO : vende
    ProductoDTO "0..*" --> "0..1" CategoriaDTO : pertenece a
```

**Puntos clave:**

- **Herencia y clase abstracta:** `Persona` no se puede crear directamente (`abstract`). `ClienteDTO` hereda sus datos y **sobrescribe** `ObtenerInformacion()` → **polimorfismo**.
- **Cabecera-detalle:** una `VentaDTO` tiene una lista de `DetalleVentaDTO` (una línea por producto).
- La categoría es opcional (`0..1`): un producto puede no tener categoría.

### DTO de reportes

No son tablas: los calcula `ReporteBLL` a partir de las ventas.

```mermaid
classDiagram
    direction LR
    class ProductoVendidoDTO {
        +string Codigo
        +string Nombre
        +int CantidadVendida
        +decimal TotalVendido
    }
    class ClienteReporteDTO {
        +int Id
        +string Nombre
        +string Telefono
        +string Correo
        +int CantidadCompras
        +decimal TotalComprado
    }
    class ResumenVentasDTO {
        +int CantidadVentas
        +decimal TotalVendido
        +decimal TicketPromedio
        +int ProductosBajoStock
    }
```

---

## 2. Capa de datos: Repositorio + DAO + Factory

```mermaid
classDiagram
    direction TB

    class IProductoRepositorio {
        <<interface>>
        +Insertar(ProductoDTO) void
        +ObtenerTodos() List~ProductoDTO~
        +ObtenerPorCodigo(string) ProductoDTO
        +Actualizar(ProductoDTO) bool
        +Eliminar(string) bool
    }
    class IClienteRepositorio {
        <<interface>>
        +Insertar(ClienteDTO) void
        +ObtenerTodos() List~ClienteDTO~
        +ObtenerPorId(int) ClienteDTO
        +Actualizar(ClienteDTO) bool
        +Eliminar(int) bool
    }
    class ICategoriaRepositorio {
        <<interface>>
        +ObtenerTodas() List~CategoriaDTO~
        +Insertar(CategoriaDTO) void
    }
    class IVentaRepositorio {
        <<interface>>
        +Registrar(VentaDTO) void
        +ObtenerTodas() List~VentaDTO~
        +ObtenerDetalles(int) List~DetalleVentaDTO~
        +ObtenerTodosLosDetalles() List~DetalleVentaDTO~
        +Eliminar(int) bool
    }

    class ProductoDAO
    class ClienteDAO
    class CategoriaDAO
    class VentaDAO

    class FabricaRepositorios {
        <<static>>
        +CrearProductoRepositorio() IProductoRepositorio
        +CrearClienteRepositorio() IClienteRepositorio
        +CrearCategoriaRepositorio() ICategoriaRepositorio
        +CrearVentaRepositorio() IVentaRepositorio
    }

    class ConexionBD {
        <<static>>
        +string CadenaConexion
        +ObtenerConexion() MySqlConnection
        +ProbarConexion() bool
        +ValorONulo(string) object
    }

    IProductoRepositorio <|.. ProductoDAO
    IClienteRepositorio <|.. ClienteDAO
    ICategoriaRepositorio <|.. CategoriaDAO
    IVentaRepositorio <|.. VentaDAO

    FabricaRepositorios ..> ProductoDAO : crea
    FabricaRepositorios ..> ClienteDAO : crea
    FabricaRepositorios ..> CategoriaDAO : crea
    FabricaRepositorios ..> VentaDAO : crea

    ProductoDAO ..> ConexionBD : usa
    ClienteDAO ..> ConexionBD : usa
    CategoriaDAO ..> ConexionBD : usa
    VentaDAO ..> ConexionBD : usa
```

**Puntos clave:**

- Cada DAO **implementa** su interfaz (`<|..`). Los métodos de los DAO son los mismos de la interfaz, por eso no se repiten.
- La fábrica es el **único lugar** que crea los DAO; devuelve siempre la **interfaz**.
- Todos los DAO usan `ConexionBD` para abrir la conexión con MySQL.

---

## 3. Capa de negocio (BLL)

```mermaid
classDiagram
    direction LR

    class ClienteBLL {
        -IClienteRepositorio clienteRepositorio
        +ClienteBLL()
        +ClienteBLL(IClienteRepositorio)
        +ObtenerTodos() List~ClienteDTO~
        +BuscarPorId(int) ClienteDTO
        +Agregar(ClienteDTO) void
        +Actualizar(ClienteDTO) void
        +Eliminar(int) void
        -LimpiarEspacios(ClienteDTO) void
        -Validar(ClienteDTO) void
    }

    class ProductoBLL {
        -IProductoRepositorio productoRepositorio
        +ProductoBLL()
        +ProductoBLL(IProductoRepositorio)
        +ObtenerTodos() List~ProductoDTO~
        +Buscar(string) List~ProductoDTO~
        +ObtenerConStock() List~ProductoDTO~
        +Agregar(ProductoDTO) void
        +Actualizar(ProductoDTO) void
        +Eliminar(string) void
        -LimpiarEspacios(ProductoDTO) void
        -Validar(ProductoDTO) void
    }

    class CategoriaBLL {
        -ICategoriaRepositorio categoriaRepositorio
        +CategoriaBLL()
        +CategoriaBLL(ICategoriaRepositorio)
        +ObtenerTodas() List~CategoriaDTO~
        +Agregar(CategoriaDTO) void
    }

    class VentaBLL {
        -IVentaRepositorio ventaRepositorio
        +VentaBLL()
        +VentaBLL(IVentaRepositorio)
        +AgregarProducto(VentaDTO, ProductoDTO, int) void
        +QuitarProducto(VentaDTO, string) void
        +CalcularTotal(VentaDTO) decimal
        +Registrar(VentaDTO) void
        +Eliminar(int) void
        +ObtenerTodas() List~VentaDTO~
        +ObtenerDetalles(int) List~DetalleVentaDTO~
        +CalcularTotalVendido() decimal
        +ObtenerPorCliente(int) List~VentaDTO~
    }

    class ReporteBLL {
        -IVentaRepositorio ventaRepositorio
        -IProductoRepositorio productoRepositorio
        -IClienteRepositorio clienteRepositorio
        +ReporteBLL()
        +ReporteBLL(IVentaRepositorio, IProductoRepositorio, IClienteRepositorio)
        +ObtenerVentas(DateTime, DateTime, int) List~VentaDTO~
        +ObtenerDetalleVenta(int) List~DetalleVentaDTO~
        +ObtenerProductos(bool, int) List~ProductoDTO~
        +ObtenerProductosMasVendidos(DateTime, DateTime) List~ProductoVendidoDTO~
        +ObtenerResumenClientes(DateTime, DateTime) List~ClienteReporteDTO~
        +ObtenerVentasPorDia(DateTime, DateTime) SortedDictionary
        +ObtenerResumen(DateTime, DateTime, int) ResumenVentasDTO
        -ValidarRango(DateTime, DateTime) void
    }

    class IClienteRepositorio
    <<interface>> IClienteRepositorio
    class IProductoRepositorio
    <<interface>> IProductoRepositorio
    class ICategoriaRepositorio
    <<interface>> ICategoriaRepositorio
    class IVentaRepositorio
    <<interface>> IVentaRepositorio

    ClienteBLL --> IClienteRepositorio
    ProductoBLL --> IProductoRepositorio
    CategoriaBLL --> ICategoriaRepositorio
    VentaBLL --> IVentaRepositorio
    ReporteBLL --> IVentaRepositorio
    ReporteBLL --> IProductoRepositorio
    ReporteBLL --> IClienteRepositorio
```

**Puntos clave:**

- Las BLL guardan la **interfaz** (`-IClienteRepositorio`), nunca el DAO. Por eso no dependen de MySQL.
- Todas tienen **dos constructores**: uno vacío (usa la fábrica) y otro que recibe el repositorio (para pruebas).
- Los métodos `Validar` y `LimpiarEspacios` son **privados**: son detalles internos de la BLL.

---

## 4. Presentación, excepciones y utilidades

```mermaid
classDiagram
    direction LR

    class Form
    <<WinForms>> Form
    class Control
    <<WinForms>> Control
    class Exception
    <<dotNET>> Exception

    class FormPrincipal
    class FormClientes
    class FormProductos
    class FormVentas
    class FormReportes

    class GraficoBarras {
        +string Titulo
        +Color ColorBarras
        +string FormatoValores
        +MostrarDatos(List~string~, List~decimal~) void
        #OnPaint(PaintEventArgs) void
    }

    class ValidacionException
    class StockInsuficienteException

    class Mensajes {
        <<static>>
        +Info(string) void
        +Advertencia(string) void
        +Error(Exception) void
        +Confirmar(string) bool
    }
    class Logger {
        <<static>>
        +RegistrarError(Exception) void
    }
    class ExportadorExcel {
        <<static>>
        +Exportar(DataGridView, string, string, string) void
    }
    class ExportadorPdf {
        <<static>>
        +Exportar(DataGridView, string, string, string) void
    }

    Form <|-- FormPrincipal
    Form <|-- FormClientes
    Form <|-- FormProductos
    Form <|-- FormVentas
    Form <|-- FormReportes
    Control <|-- GraficoBarras
    Exception <|-- ValidacionException
    Exception <|-- StockInsuficienteException

    FormReportes *-- GraficoBarras : 2 gráficos
    FormReportes ..> ExportadorExcel
    FormReportes ..> ExportadorPdf
    Mensajes ..> Logger : anota errores
```

**Puntos clave:**

- Los formularios **heredan** de `Form` (WinForms).
- `GraficoBarras` hereda de `Control` y **sobrescribe** `OnPaint` para dibujarse → polimorfismo.
- Las excepciones propias **heredan** de `Exception`.
- `Mensajes`, `Logger` y los exportadores son **estáticos**: no se crean objetos, se usan directamente (`Mensajes.Info(...)`).

---

## 5. Qué formulario usa qué BLL

```mermaid
flowchart LR
    FP[FormPrincipal] --> FC[FormClientes]
    FP --> FPr[FormProductos]
    FP --> FV[FormVentas]
    FP --> FR[FormReportes]

    FC --> CB[ClienteBLL]
    FPr --> PB[ProductoBLL]
    FPr --> CaB[CategoriaBLL]
    FV --> VB[VentaBLL]
    FV --> CB
    FV --> PB
    FR --> RB[ReporteBLL]
    FR --> CB
```
