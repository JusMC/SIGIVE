# Documentación de SIGIVE

Documentación técnica del **Sistema de Gestión de Inventario y Ventas** (Proyecto Final, Programación 5).

| Documento | Para qué leerlo |
|---|---|
| [ARQUITECTURA.md](ARQUITECTURA.md) | **Empezar aquí.** Cómo está organizado el sistema, por qué se usaron capas y patrones (DTO, DAO, Repositorio, Factory), principios SOLID, manejo de errores y decisiones de diseño |
| [UML.md](UML.md) | Diagramas UML de clases: entidades, capa de datos, capa de negocio y presentación |
| [BASE_DE_DATOS.md](BASE_DE_DATOS.md) | Diagrama entidad-relación, tablas, columnas y reglas de la base de datos MySQL |
| [FLUJOS.md](FLUJOS.md) | Paso a paso (diagramas de secuencia) de agregar un cliente, registrar una venta y generar un reporte |
| [ARCHIVOS.md](ARCHIVOS.md) | Qué hace cada archivo de código, en palabras sencillas |
| [Proyecto Final Ventas.pdf](Proyecto%20Final%20Ventas.pdf) | Enunciado y requisitos del proyecto |

## Comentarios en el código

Además de estos documentos, el código tiene **comentarios XML** (`/// <summary>`) en todas las clases, métodos y propiedades públicas. Visual Studio los muestra al pasar el mouse sobre cualquier método.

El proyecto tiene activada la opción `GenerateDocumentationFile`: si alguien agrega un método o propiedad pública **sin comentario**, el compilador muestra el aviso **CS1591**. La meta es mantener **0 avisos**.

## Cómo ver los diagramas

Los diagramas están escritos en [Mermaid](https://mermaid.js.org/):

- **En GitHub:** se dibujan automáticamente al abrir el archivo `.md`.
- **En VS Code:** con la extensión *Markdown Preview Mermaid Support* (Ctrl+Shift+V para la vista previa).
- **Como imagen** (para Word o la presentación): copiar el bloque en [mermaid.live](https://mermaid.live) y exportar a PNG o SVG.
