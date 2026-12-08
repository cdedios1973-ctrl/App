# ADR-0013: Gestión de vigencia de impuestos (IVA) en Presupuestos y conversión a Pedidos

## Estado: Aceptado
• Fecha: 2026-12-08
• Contexto: Módulo de Facturación (Quote -> Order -> DeliveryNote -> Invoice)

## Contexto y Problema

En el ciclo comercial del ERP, un presupuesto (Quote) puede permanecer abierto durante semanas o meses antes de que el cliente lo acepte y se convierta en un pedido (Order).
Según la normativa fiscal vigente (devengo del impuesto), el tipo de IVA aplicable en un pedido o factura debe ser el vigente en el momento de la operación, y no necesariamente el que estaba en vigor cuando se emitió el presupuesto original. Si los tipos impositivos cambian en la tabla maestra de impuestos (Taxes) mientras un presupuesto está pendiente, arrastrar ciegamente el porcentaje histórico al crear el pedido provocaría errores fiscales y contables.

## Decisión

Implementar un modelo híbrido de inmutabilidad histórica con validación de vigencia en transición de estado:
1. Tabla Maestra de Impuestos (Tax): Contendrá el catálogo de impuestos con sus porcentajes y rangos de vigencia (ValidFrom, ValidTo o estado activo).
2. Snapshot en Líneas de Presupuesto (QuoteLine): Cada línea almacenará tanto la referencia al impuesto (TaxId) como el porcentaje congelado en el momento de su creación/edición (TaxRate), preservando la integridad histórica del documento original.
3. Fecha de Validez en Cabecera (Quote.ValidUntil): Todo presupuesto tendrá una fecha límite de validez (por defecto configurable, ej. 30 días).
4. Validación Activa al Editar o Convertir (Quote -> Order):
	• Al abrir un presupuesto en FrmQuoteDetail (en estado editable) o al ejecutar el caso de uso ConvertQuoteToOrder, la capa Application comparará el TaxRate guardado en cada QuoteLine contra el tipo vigente actual en Tax.
	• Si existe discrepancia (o si ValidUntil < Today), el sistema bloqueará la conversión silenciosa y notificará al usuario mediante la vista (IQuoteDetailView), ofreciendo actualizar las líneas al tipo de IVA vigente antes de confirmar el pedido.

## Consecuencias

## Positivas

• Cumplimiento fiscal garantizado: Ningún pedido (Order) ni factura (Invoice) se generará con tipos de IVA obsoletos de forma accidental.
• Trazabilidad histórica: Los presupuestos antiguos mantienen intactos los importes y porcentajes con los que fueron entregados al cliente en su día.
• Desacoplamiento limpio: La regla de validación reside en Application (dentro del Vertical Slice correspondiente), manteniendo Domain puro y Infra.Db libre de lógica de negocio.

## Negativas / Compromisos

• Fricción controlada en la UI: El usuario debe confirmar explícitamente la actualización de impuestos cuando intenta rescatar o convertir un presupuesto antiguo afectado por un cambio normativo.
• Dependencia de consulta al cargar: Cargar un presupuesto editable requiere consultar los tipos vigentes en la tabla Tax para realizar la comparación en memoria.
