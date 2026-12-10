# Arquitectura de SIGIVE

Este documento explica **cómo está organizado** el sistema y **por qué** se eligió esa organización.

---

## 1. La idea general: una tienda con departamentos

El programa está dividido en **capas**. Cada capa tiene **un solo trabajo** y solo habla con la capa de al lado.

| Capa | Carpeta | En la tienda sería... | Su trabajo |
|---|---|---|---|
| Presentación | `Views/` | El **mostrador** | Mostrar pantallas, leer lo que escribe el usuario y mostrar mensajes |
| Negocio | `BLL/` | El **encargado** | Revisar las reglas (validar) y hacer cálculos |
| Datos | `DAL/` | La **bodega** | Guardar y buscar datos en MySQL |
| Transporte | `DTO/` | Las **cajas** | Llevar los datos de una capa a otra |

```mermaid
flowchart TB
    U([Usuario])
    subgraph P["Presentación — Views/"]
        F["Formularios WinForms<br/>FormClientes, FormProductos,<br/>FormVentas, FormReportes"]
    end
    subgraph N["Negocio — BLL/"]
        B["ClienteBLL, ProductoBLL,<br/>VentaBLL, ReporteBLL"]
    end
    subgraph D["Datos — DAL/"]
        I["Interfaces de repositorio<br/>IClienteRepositorio, ..."]
        FA["FabricaRepositorios"]
        DAO["DAO<br/>ClienteDAO, ProductoDAO, VentaDAO"]
    end
    DB[("MySQL<br/>sistema_ventas")]
    DTO["DTO/<br/>ClienteDTO, ProductoDTO,<br/>VentaDTO, ..."]

    U --> F
    F -->|llama| B
    B -->|usa la interfaz| I
    B -.->|pide el repositorio| FA
    FA -.->|crea| DAO
    DAO -->|implementa| I
    DAO -->|SQL con parámetros| DB
    DTO -.-|viajan entre todas las capas| B
```

**Regla de oro:** un formulario **nunca** escribe SQL y un DAO **nunca** muestra un mensaje. Cada cosa en su capa.

Además hay tres carpetas de apoyo que cualquier capa puede usar:

| Carpeta | Para qué |
|---|---|
| `Excepciones/` | Errores propios del sistema (`ValidacionException`, `StockInsuficienteException`) |
| `Utilidades/` | Herramientas: `Logger` (anota errores) y exportadores a Excel y PDF |
| `Views/Controles/` | Controles visuales propios (`GraficoBarras`) |

---

## 2. ¿Por qué capas y no todo en el formulario?

Si todo estuviera en el formulario (SQL, validaciones y pantalla juntos):

- Un cambio en la base de datos obligaría a revisar **todas** las pantallas.
- La misma validación se repetiría en varios lugares (y en algún lugar se olvidaría).
- No se podría probar la lógica sin abrir la ventana y sin MySQL.

Con capas:

| Ventaja | Ejemplo en SIGIVE |
|---|---|
| **Cada cosa se cambia en un solo lugar** | La regla "el correo no se puede repetir" está solo en `ClienteBLL` |
| **Se puede reutilizar** | `ReporteBLL` y `FormVentas` usan los mismos datos de ventas sin repetir SQL |
| **Se puede probar sin MySQL** | Las BLL reciben repositorios "falsos" en memoria (ver sección 4) |
| **Se puede trabajar en equipo** | Una persona hace pantallas y otra hace consultas sin pisarse |

---

## 3. Los patrones de diseño

Un **patrón de diseño** es una solución conocida a un problema que se repite. SIGIVE usa cuatro.

### 3.1 DTO (Data Transfer Object)

**Qué es:** una clase sencilla que solo tiene propiedades (datos), casi sin lógica.

**Problema que resuelve:** hay que pasar los datos de un producto (código, nombre, precio, stock...) entre el formulario, la BLL y el DAO. Pasarlos como 7 parámetros sueltos sería incómodo y fácil de equivocar.

**En SIGIVE:** `ProductoDTO`, `ClienteDTO`, `VentaDTO`, `DetalleVentaDTO`, etc. Además hay DTO solo para reportes (`ProductoVendidoDTO`, `ClienteReporteDTO`, `ResumenVentasDTO`) que no son tablas: los calcula la BLL.

```csharp
ProductoDTO producto = new ProductoDTO();
producto.Codigo = "P001";
producto.Precio = 500;
productoBLL.Agregar(producto);   // viaja "en una caja"
```

### 3.2 DAO (Data Access Object)

**Qué es:** una clase por tabla que contiene **todo el SQL** de esa tabla.

**Problema que resuelve:** que el SQL quede disperso por todo el programa.

**En SIGIVE:** `ClienteDAO`, `ProductoDAO`, `CategoriaDAO`, `VentaDAO`. Los DAO **no validan nada**: solo ejecutan la consulta. Todas las consultas usan **parámetros** (`@codigo`, `@nombre`...) para evitar **SQL Injection**.

### 3.3 Repositorio

**Qué es:** una **interfaz** (un contrato) que dice **qué** operaciones de datos existen, sin decir **cómo** se hacen.

**Problema que resuelve:** antes, cada BLL hacía `new ProductoDAO()` y quedaba atada a MySQL para siempre. Con la interfaz, la BLL solo sabe que "alguien" sabe `ObtenerTodos()`, `Insertar()`, etc.

**En SIGIVE:** `DAL/Interfaces/` tiene una interfaz por entidad (`IProductoRepositorio`, `IClienteRepositorio`, `ICategoriaRepositorio`, `IVentaRepositorio`). Cada DAO la implementa:

```csharp
public class ProductoDAO : IProductoRepositorio   // "cumplo el contrato"
```

> **¿Repositorio y DAO no son lo mismo?** Trabajan juntos: el **repositorio es la interfaz** que conoce la BLL, y el **DAO es la implementación** con MySQL que cumple esa interfaz.

### 3.4 Factory (Fábrica)

**Qué es:** una clase cuyo único trabajo es **crear objetos**.

**Problema que resuelve:** alguien tiene que decidir qué clase concreta se usa (`ProductoDAO`). Si esa decisión estuviera en cada BLL, cambiarla obligaría a tocar todas.

**En SIGIVE:** `DAL/FabricaRepositorios.cs` es el **único lugar** del proyecto donde aparece `new ProductoDAO()`. Devuelve la **interfaz**, no la clase:

```csharp
public static IProductoRepositorio CrearProductoRepositorio()
{
    return new ProductoDAO();
}
```

---

## 4. Cómo se conectan Repositorio + Factory en las BLL

Cada BLL tiene **dos constructores**:

```csharp
public class ProductoBLL
{
    private IProductoRepositorio productoRepositorio;   // interfaz, no ProductoDAO

    // 1) El que usan los formularios: le pide el repositorio a la fábrica
    public ProductoBLL() : this(FabricaRepositorios.CrearProductoRepositorio())
    {
    }

    // 2) El que usan las pruebas: recibe el repositorio que se le pase
    public ProductoBLL(IProductoRepositorio productoRepositorio)
    {
        this.productoRepositorio = productoRepositorio;
    }
}
```

- En el programa normal: `new ProductoBLL()` → la fábrica entrega un `ProductoDAO` → MySQL.
- En una prueba: `new ProductoBLL(new RepositorioFalso())` → datos en una lista, **sin MySQL**.

Esto se usó para verificar los reportes: se probaron con 25 ventas de ejemplo en memoria sin tocar la base de datos.

---

## 5. Principios SOLID que se aplican

| Principio | Cómo se cumple |
|---|---|
| **S** — Responsabilidad única | Cada capa y cada clase hace una sola cosa (el DAO solo SQL, la BLL solo reglas, el formulario solo pantalla) |
| **O** — Abierto/Cerrado | Se puede agregar otra forma de guardar datos (ej. JSON) creando una clase nueva que implemente la interfaz, sin modificar las BLL |
| **L** — Sustitución de Liskov | Cualquier `IProductoRepositorio` (MySQL o falso) funciona igual en `ProductoBLL`; cualquier `Persona` puede usar `ObtenerInformacion()` |
| **I** — Segregación de interfaces | Hay una interfaz pequeña por entidad, con solo los métodos que esa entidad necesita (Ventas no tiene `Eliminar`, Categorías no tiene `Actualizar`) |
| **D** — Inversión de dependencias | Las BLL dependen de interfaces (abstracciones), no de `ProductoDAO` ni de MySQL (detalles) |

---

## 6. Manejo de errores

Hay **dos tipos de errores** y se tratan distinto:

| Tipo | Ejemplo | Qué pasa |
|---|---|---|
| **Error del usuario** | Nombre vacío, precio negativo, no hay stock | La BLL lanza `ValidacionException` o `StockInsuficienteException` → el formulario muestra **un aviso claro** con el mensaje |
| **Error del programa** | MySQL apagado, archivo bloqueado | El formulario lo atrapa con `catch (Exception)` → `Mensajes.Error()` lo **anota en `errores.log`** y muestra un mensaje amigable, sin detalles técnicos |

Patrón que se repite en todos los botones:

```csharp
try
{
    clienteBLL.Agregar(cliente);
    Mensajes.Info("Cliente agregado.");
}
catch (ValidacionException ex)   // primero la específica...
{
    Mensajes.Advertencia(ex.Message);
}
catch (Exception ex)             // ...y al final la general
{
    Mensajes.Error(ex);
}
```

---

## 7. Decisiones de diseño (y por qué)

| Decisión | Por qué |
|---|---|
| **Transacción al registrar una venta** (`VentaDAO.Registrar`) | Una venta escribe en 3 lugares: `ventas`, `detalle_venta` y `productos` (stock). Si algo falla a la mitad, `Rollback()` deshace todo y los datos nunca quedan a medias |
| **`UPDATE ... WHERE stock >= @cantidad`** | Si dos personas venden el último producto al mismo tiempo, solo una lo logra; la otra recibe "no hay stock suficiente" |
| **Guardar `precio_unitario` en el detalle** | Si mañana sube el precio del producto, las ventas viejas deben conservar el precio con el que se vendieron |
| **`decimal` para dinero** (no `double`) | `double` tiene errores de redondeo con decimales (0.1 + 0.2 ≠ 0.3); `decimal` no |
| **Código del producto como texto** (`"P001"`) | Así lo maneja una tienda real; además sirve como llave primaria |
| **Campos opcionales como `NULL`** (`ConexionBD.ValorONulo`) | Un teléfono vacío se guarda como `NULL` y no como `""`, que es lo correcto en bases de datos |
| **Eliminar una venta devuelve el stock en una transacción** (`VentaDAO.Eliminar`) | Es la operación inversa de registrar: suma las cantidades al stock y borra detalles y cabecera, todo o nada. La venta se bloquea con `FOR UPDATE` para que dos eliminaciones al mismo tiempo no devuelvan el stock dos veces |
| **Eliminar la venta (y no "anularla")** | Es más simple y es lo que se pidió. En un negocio real se suele **anular** (marcarla como anulada y conservarla) para no perder el historial contable |
| **No dejar borrar clientes/productos con ventas** | Se perdería el historial. MySQL lo impide con la llave foránea (error 1451) y la BLL lo convierte en un aviso claro |
| **Una interfaz por entidad** (no `IRepositorio<T>` genérico) | Las entidades no tienen las mismas operaciones; una genérica obligaría a dejar métodos vacíos |
| **Gráficos propios con GDI+** (`GraficoBarras`) | Se probó la librería ScottPlot, pero traía dependencias de .NET Framework con advertencias de compatibilidad. Un control propio no necesita nada extra y se explica fácil |
| **ClosedXML y QuestPDF para exportar** | Son librerías gratuitas, modernas y compatibles con .NET 8. QuestPDF usa la licencia Community (gratis para uso académico) |
| **Exportadores reciben un `DataGridView`** | Un solo exportador sirve para cualquier tabla, y exporta exactamente las columnas y formatos que se ven en pantalla |

---

## 8. Limitaciones conocidas

Para ser honestos con lo que se podría mejorar:

1. **La cadena de conexión está escrita en el código** (`ConexionBD.cs`). Lo ideal es leerla de un archivo de configuración (JSON).
2. **`ProductoBLL` y `ClienteBLL` atrapan `MySqlException`** (error 1451). Funciona, pero deja a la BLL sabiendo un poco de MySQL. Lo ideal sería que el DAO la convirtiera en una excepción propia.
3. **La fábrica es estática y simple.** Es suficiente para este proyecto; en sistemas grandes se usa un contenedor de inyección de dependencias.
4. **Algunas consultas traen todos los registros y filtran con LINQ en memoria** (ej. búsqueda de productos, reportes). Con pocos datos es más simple y claro; con miles de registros convendría filtrar en el SQL.
