# Flujos principales de SIGIVE

Este documento muestra, paso a paso, **qué clase hace qué** en las operaciones más importantes. Así se ve cómo trabajan juntas las capas.

---

## 1. Agregar un cliente (CRUD típico)

Todos los CRUD (clientes, productos) siguen este mismo camino.

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormClientes
    participant B as ClienteBLL
    participant R as IClienteRepositorio<br/>(ClienteDAO)
    participant DB as MySQL

    U->>F: Escribe los datos y presiona "Agregar"
    F->>F: LeerFormulario() → ClienteDTO
    F->>B: Agregar(cliente)
    B->>B: LimpiarEspacios() y Validar()
    alt Datos inválidos (nombre vacío, correo mal escrito o repetido)
        B-->>F: throw ValidacionException("...")
        F-->>U: Aviso amarillo con el mensaje
    else Datos correctos
        B->>R: Insertar(cliente)
        R->>DB: INSERT INTO clientes ... (con parámetros)
        DB-->>R: Id nuevo
        R-->>B: cliente.Id = Id nuevo
        B-->>F: (sin error)
        F-->>U: "Cliente agregado." y recarga la tabla
    end
```

**En palabras:**
1. El **formulario** lee las cajas de texto y arma un `ClienteDTO` (la "caja").
2. La **BLL** limpia espacios y revisa las reglas. Si algo está mal, lanza `ValidacionException`.
3. Si todo está bien, el **DAO** ejecuta el `INSERT` con parámetros.
4. El formulario muestra el resultado. El formulario **nunca** valida ni escribe SQL.

---

## 2. Registrar una venta (el flujo más importante)

### 2.1 Armar la venta en pantalla (todavía no se guarda nada)

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormVentas
    participant B as VentaBLL

    U->>F: Elige producto y cantidad, presiona "Agregar producto"
    F->>B: AgregarProducto(ventaActual, producto, cantidad)
    alt Cantidad mayor que el stock
        B-->>F: throw StockInsuficienteException("Solo hay X unidades...")
        F-->>U: Aviso
    else Hay stock
        alt El producto ya estaba en la venta
            B->>B: Suma la cantidad a esa línea
        else Producto nuevo
            B->>B: Crea un DetalleVentaDTO nuevo
        end
        B->>B: CalcularTotal() con LINQ Sum
        B-->>F: (sin error)
        F-->>U: Actualiza la tabla de detalle y el total
    end
```

La venta vive **solo en memoria** (`ventaActual`) mientras se arma. Todavía no se descuenta stock.

### 2.2 Guardar la venta (con transacción)

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormVentas
    participant B as VentaBLL
    participant R as IVentaRepositorio<br/>(VentaDAO)
    participant DB as MySQL

    U->>F: Presiona "Registrar venta"
    F->>B: Registrar(ventaActual)
    B->>B: ¿Hay cliente? ¿Hay al menos un producto?
    B->>B: Pone la fecha y recalcula el total
    B->>R: Registrar(venta)
    R->>DB: BEGIN TRANSACTION
    R->>DB: INSERT INTO ventas (cabecera)
    loop Por cada producto de la venta
        R->>DB: UPDATE productos SET stock = stock - cantidad<br/>WHERE codigo = ... AND stock >= cantidad
        alt 0 filas afectadas (ya no hay stock)
            R->>DB: ROLLBACK (se deshace TODO)
            R-->>F: throw StockInsuficienteException
            F-->>U: Aviso y recarga los productos
        else Stock descontado
            R->>DB: INSERT INTO detalle_venta
        end
    end
    R->>DB: COMMIT (se confirma TODO)
    R-->>F: venta.Id = número de la venta
    F-->>U: "Venta #N registrada" y limpia la pantalla
```

**¿Por qué una transacción?** Una venta escribe en **tres tablas**. Sin transacción, si falla el tercer producto, quedaría una venta guardada con solo dos productos y el stock descontado a medias. Con la transacción es **todo o nada**.

**¿Por qué revisar el stock otra vez en el `UPDATE`?** La BLL ya lo revisó al armar la venta, pero entre ese momento y el clic en "Registrar" otra persona pudo vender el mismo producto. El `AND stock >= cantidad` lo revisa en el momento exacto de guardar.

---

### 2.3 Eliminar (deshacer) una venta y devolver el stock

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormVentas
    participant B as VentaBLL
    participant R as IVentaRepositorio<br/>(VentaDAO)
    participant DB as MySQL

    U->>F: Selecciona una venta registrada y presiona "Eliminar venta"
    F->>B: ObtenerDetalles(ventaId)
    B-->>F: Productos de la venta
    F->>U: "¿Desea eliminar la venta #N? Se devolverá al inventario: ..."
    U->>F: Sí
    F->>B: Eliminar(ventaId)
    B->>B: ¿Se eligió una venta? (Id mayor a 0)
    B->>R: Eliminar(ventaId)
    R->>DB: BEGIN TRANSACTION
    R->>DB: SELECT ... FROM ventas WHERE id = ... FOR UPDATE (bloquea la venta)
    alt La venta ya no existe
        R->>DB: ROLLBACK
        R-->>B: false
        B-->>F: throw ValidacionException("La venta ya no existe...")
        F-->>U: Aviso y recarga la lista
    else La venta existe
        R->>DB: SELECT producto_codigo, cantidad FROM detalle_venta
        loop Por cada producto de la venta
            R->>DB: UPDATE productos SET stock = stock + cantidad
        end
        R->>DB: DELETE FROM detalle_venta / DELETE FROM ventas
        R->>DB: COMMIT
        R-->>B: true
        F-->>U: "Venta #N eliminada. El stock fue devuelto." y recarga productos y ventas
    end
```

**Validaciones y protecciones:**

| Qué se revisa | Dónde | Por qué |
|---|---|---|
| Que haya una venta seleccionada | Formulario y `VentaBLL` | No se puede eliminar "nada" |
| Confirmación mostrando los productos que vuelven | Formulario | Es una acción que no se puede deshacer |
| Que la venta todavía exista | `VentaDAO` (devuelve `false`) → `VentaBLL` (aviso) | Otra persona pudo eliminarla mientras tanto |
| Bloqueo de la venta (`FOR UPDATE`) | `VentaDAO` | Si dos personas eliminan la misma venta a la vez, la segunda espera y luego ya no la encuentra: **el stock no se devuelve dos veces** |
| Las cantidades se leen **de la base de datos** | `VentaDAO` | La pantalla podría estar desactualizada |
| Transacción (todo o nada) | `VentaDAO` | Si falla a la mitad, no queda stock devuelto sin borrar la venta (ni al revés) |

---

## 3. Generar un reporte y exportarlo

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormReportes
    participant B as ReporteBLL
    participant R as Repositorios
    participant X as ExportadorExcel / ExportadorPdf

    U->>F: Elige fechas y presiona "Actualizar"
    F->>B: ObtenerVentas(desde, hasta, cliente)
    B->>B: ValidarRango(desde, hasta)
    B->>R: ObtenerTodas()
    R-->>B: Lista de ventas
    B->>B: LINQ: Where (fechas y cliente) + OrderByDescending
    B-->>F: Ventas filtradas
    F->>F: Muestra la tabla y el total (DataBindingComplete pone encabezados y formatos)

    U->>F: Presiona "Exportar a PDF"
    F->>U: Diálogo "Guardar como"
    U->>F: Elige la carpeta y el nombre
    F->>X: Exportar(tabla, título, ruta, pie)
    X->>X: Toma las columnas visibles y los valores con formato
    X-->>F: Archivo creado
    F-->>U: "¿Desea abrirlo?"
```

### Cómo se calculan los "más vendidos" (con diccionario)

```mermaid
flowchart TD
    A[Ventas del rango de fechas] --> B["HashSet con los Id de esas ventas"]
    C[Todos los detalles de venta] --> D{"¿El VentaId está<br/>en el HashSet?"}
    B --> D
    D -- No --> X[Se ignora]
    D -- Sí --> E{"¿El código del producto<br/>ya está en el Dictionary?"}
    E -- No --> F["Agregar al Dictionary:<br/>código → ProductoVendidoDTO en 0"]
    E -- Sí --> G
    F --> G["Sumar cantidad y subtotal"]
    G --> H["Ordenar de mayor a menor (LINQ)"]
```

- **`HashSet`**: responde muy rápido "¿esta venta está en el rango?".
- **`Dictionary<string, ProductoVendidoDTO>`**: la llave es el código del producto, así se acumula todo lo vendido de cada producto en un solo lugar.

---

## 4. Qué pasa cuando hay un error inesperado

```mermaid
flowchart LR
    A["Error inesperado<br/>(ej: MySQL apagado)"] --> B["catch (Exception ex)<br/>en el formulario"]
    B --> C["Mensajes.Error(ex)"]
    C --> D["Logger.RegistrarError(ex)<br/>anota en errores.log"]
    C --> E["Muestra un mensaje amigable<br/>sin detalles técnicos"]
```

El archivo `errores.log` se crea junto al `.exe` (por ejemplo, `bin\Debug\net8.0-windows\errores.log`) y guarda la fecha, el tipo de error y el mensaje.
