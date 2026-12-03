# Base de datos de SIGIVE

- **Motor:** MySQL 8
- **Nombre:** `sistema_ventas`
- **Script:** [`database/schema.sql`](../database/schema.sql). Crea la base, las tablas y unos datos de prueba.
- **Codificación:** `utf8mb4`, para que se guarden bien las tildes y la ñ.

---

## 1. Diagrama entidad-relación

```mermaid
erDiagram
    categorias |o--o{ productos : "agrupa"
    clientes ||--o{ ventas : "realiza"
    ventas ||--|{ detalle_venta : "contiene"
    productos ||--o{ detalle_venta : "aparece en"

    categorias {
        INT id PK "AUTO_INCREMENT"
        VARCHAR nombre UK "obligatorio"
        VARCHAR descripcion "opcional"
    }
    productos {
        VARCHAR codigo PK "ej: P001"
        VARCHAR nombre "obligatorio"
        VARCHAR descripcion "opcional"
        DECIMAL precio "mayor o igual a 0"
        INT stock "mayor o igual a 0"
        INT categoria_id FK "opcional"
    }
    clientes {
        INT id PK "AUTO_INCREMENT"
        VARCHAR nombre "obligatorio"
        VARCHAR telefono "opcional"
        VARCHAR correo UK "opcional"
    }
    ventas {
        INT id PK "AUTO_INCREMENT"
        DATETIME fecha "fecha y hora"
        INT cliente_id FK "obligatorio"
        DECIMAL total "suma de subtotales"
    }
    detalle_venta {
        INT id PK "AUTO_INCREMENT"
        INT venta_id FK "obligatorio"
        VARCHAR producto_codigo FK "obligatorio"
        INT cantidad "mayor a 0"
        DECIMAL precio_unitario "precio al vender"
        DECIMAL subtotal "calculado"
    }
```

**Cómo leer las relaciones:**

| Relación | Se lee | Significa |
|---|---|---|
| `categorias \|o--o{ productos` | Una categoría tiene **cero o muchos** productos, y un producto tiene **cero o una** categoría | Puede haber categorías sin productos y productos sin categoría |
| `clientes \|\|--o{ ventas` | Un cliente tiene **cero o muchas** ventas | Un cliente nuevo todavía no compró nada |
| `ventas \|\|--\|{ detalle_venta` | Una venta tiene **uno o muchos** detalles | No existe una venta sin productos |
| `productos \|\|--o{ detalle_venta` | Un producto aparece en **cero o muchos** detalles | Un producto puede no haberse vendido nunca |

---

## 2. Tablas

### `categorias`
Agrupa los productos (Bebidas, Snacks, Limpieza...).

| Columna | Tipo | Reglas | Por qué |
|---|---|---|---|
| `id` | INT | PK, AUTO_INCREMENT | MySQL asigna el número solo |
| `nombre` | VARCHAR(100) | NOT NULL, UNIQUE | No tiene sentido tener dos categorías "Bebidas" |
| `descripcion` | VARCHAR(255) | opcional | |

### `productos`

| Columna | Tipo | Reglas | Por qué |
|---|---|---|---|
| `codigo` | VARCHAR(20) | PK | Es el código que usa la tienda ("P001"); por eso no es un número automático |
| `nombre` | VARCHAR(100) | NOT NULL | |
| `descripcion` | VARCHAR(255) | opcional | |
| `precio` | DECIMAL(10,2) | NOT NULL, `CHECK (precio >= 0)` | DECIMAL guarda dinero exacto, sin errores de redondeo |
| `stock` | INT | NOT NULL, DEFAULT 0, `CHECK (stock >= 0)` | El stock **nunca** puede quedar negativo, aunque falle el programa |
| `categoria_id` | INT | FK → `categorias.id`, `ON DELETE SET NULL` | Si se borra una categoría, sus productos quedan "sin categoría" en lugar de borrarse |

### `clientes`

| Columna | Tipo | Reglas | Por qué |
|---|---|---|---|
| `id` | INT | PK, AUTO_INCREMENT | |
| `nombre` | VARCHAR(100) | NOT NULL | |
| `telefono` | VARCHAR(20) | opcional | Texto (y no número) porque lleva guiones y puede empezar con 0 |
| `correo` | VARCHAR(100) | UNIQUE, opcional | Dos clientes no pueden tener el mismo correo. Varios `NULL` sí se permiten |

### `ventas` (cabecera)

| Columna | Tipo | Reglas | Por qué |
|---|---|---|---|
| `id` | INT | PK, AUTO_INCREMENT | Es el número de la venta |
| `fecha` | DATETIME | NOT NULL, DEFAULT ahora | Guarda fecha **y hora** |
| `cliente_id` | INT | NOT NULL, FK → `clientes.id` | Toda venta es de un cliente. Para ventas sin cliente existe "Cliente Contado" |
| `total` | DECIMAL(12,2) | NOT NULL | Se guarda para no tener que sumar los detalles cada vez que se lista |

### `detalle_venta` (detalle)

| Columna | Tipo | Reglas | Por qué |
|---|---|---|---|
| `id` | INT | PK, AUTO_INCREMENT | |
| `venta_id` | INT | FK → `ventas.id`, `ON DELETE CASCADE` | Si se borra una venta, sus líneas se borran con ella |
| `producto_codigo` | VARCHAR(20) | FK → `productos.codigo` | |
| `cantidad` | INT | `CHECK (cantidad > 0)` | No se pueden vender 0 unidades ni cantidades negativas |
| `precio_unitario` | DECIMAL(10,2) | NOT NULL | **Precio en el momento de la venta.** Si el producto sube de precio después, la venta vieja no cambia |
| `subtotal` | DECIMAL(12,2) | `GENERATED ALWAYS AS (cantidad * precio_unitario) STORED` | **Columna calculada:** MySQL la calcula solo, así nunca queda mal |

---

## 3. Reglas que protegen los datos

La base de datos tiene sus propias reglas, aparte de las validaciones del programa. Así, aunque el programa tuviera un error, los datos no se dañan:

| Regla | Qué impide |
|---|---|
| `CHECK (precio >= 0)`, `CHECK (stock >= 0)` | Precios o stock negativos |
| `CHECK (cantidad > 0)` | Líneas de venta con 0 unidades |
| `UNIQUE` en `categorias.nombre` y `clientes.correo` | Categorías o correos repetidos |
| FK `ventas.cliente_id` (sin `ON DELETE`) | Borrar un cliente que tiene ventas. MySQL devuelve el **error 1451**, y `ClienteBLL` lo convierte en un aviso claro |
| FK `detalle_venta.producto_codigo` (sin `ON DELETE`) | Borrar un producto que ya se vendió (también **error 1451**) |

---

## 4. Cómo se accede desde C#

- **ADO.NET + MySql.Data:** `MySqlConnection`, `MySqlCommand` y `MySqlDataReader`.
- **Una conexión por operación**, dentro de un `using`, que la cierra sola aunque haya error:

  ```csharp
  using (MySqlConnection conn = ConexionBD.ObtenerConexion())
  {
      conn.Open();
      // ...consulta...
  }   // aquí se cierra automáticamente
  ```

- **Siempre con parámetros**, nunca concatenando texto. Así se evita **SQL Injection**:

  ```csharp
  // ✅ Correcto (así está en SIGIVE)
  cmd.CommandText = "SELECT ... FROM productos WHERE codigo = @codigo";
  cmd.Parameters.AddWithValue("@codigo", codigo);

  // ❌ Peligroso: si alguien escribe  ' OR '1'='1  ve todos los registros
  cmd.CommandText = "SELECT ... FROM productos WHERE codigo = '" + codigo + "'";
  ```

- **Transacción en las ventas** (`VentaDAO.Registrar`): la cabecera, los detalles y la rebaja de stock se guardan **todos o ninguno**. Ver [FLUJOS.md](FLUJOS.md).

---

## 5. Datos de prueba incluidos

El script inserta:

- **3 categorías:** Bebidas, Snacks, Limpieza.
- **4 productos:** Agua 600ml, Refresco 2L, Papas fritas, Jabón líquido.
- **3 clientes:** Cliente Contado (para ventas sin cliente registrado), María Rodríguez, Carlos Jiménez.
- **0 ventas:** se registran desde la aplicación.

> ⚠️ La parte de datos de prueba se debe ejecutar **una sola vez**. Si se ejecuta de nuevo, MySQL da error por códigos y nombres repetidos.
