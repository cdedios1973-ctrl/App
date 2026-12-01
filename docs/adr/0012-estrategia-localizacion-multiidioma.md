# ADR-0012: Estrategia de Localización y Soporte Multi-idioma

## Estado
Aplazado / Futurible (Preparado por diseño)

## Contexto
Se contempla la posibilidad de que el ERP requiera soporte para múltiples idiomas (ej. Español e Inglés) tanto en los elementos visuales de la interfaz de usuario (formularios, botones, etiquetas) como en los mensajes dinámicos y errores devueltos por el sistema. 

Tras evaluar distintas alternativas arquitectónicas y analizar su impacto en un desarrollo unipersonal de WinForms (como el uso de ensamblados satélite independientes o el almacenamiento de traducciones en SQLite), se determina aplicar los principios **KISS** y **YAGNI**, posponiendo la traducción activa hasta alcanzar un Producto Mínimo Viable (MVP) estable para no frenar el desarrollo del núcleo de negocio.

## Decisión
Adoptar desde esta fase una **estrategia de diseño desacoplada** basada en los archivos de recursos nativos de .NET (`.resx`) y enumeraciones tipadas (`enum`), dejando la arquitectura preparada por diseño sin implementar aún los idiomas secundarios:

1. **Capas `Core` (`Domain` / `Application`) y `ERP.Infrastructure.Sqlite`:** Prohibido devolver cadenas de texto literales destinadas al usuario final. Todos los errores y estados de negocio se comunicarán exclusivamente mediante `enum` tipados (ej. `UserError.NotFound`).
2. **Capas `ERP.Infrastructure.Common` / `Services`:** Definirán el contrato `ILocalizationService` y la gestión de cultura del hilo actual (`CultureInfo.CurrentUICulture`), manteniéndose completamente libres de referencias a `System.Windows.Forms`.
3. **Capa `ERP.Views.WinForms.UI`:** Cuando se active el multi-idioma, la interfaz visual se gestionará mediante la propiedad nativa `Localizable = True` de WinForms (`.resx` por formulario) y la traducción de los `enum` de error mediante archivos de recursos globales en la propia capa de presentación.

## Consecuencias
### Positivas:
* **Velocidad de Desarrollo:** Se avanza en la lógica de negocio y construcción de pantallas en un único idioma base sin multiplicar el trabajo diario de diseño.
* **Cero Deuda Técnica:** Al aislar los textos literales de las capas internas, activar un segundo idioma en el futuro no requerirá refactorizar servicios, casos de uso ni consultas a SQLite.
* **Cumplimiento SOLID:** Se respeta la separación de responsabilidades y la inversión de dependencias entre la infraestructura y la interfaz gráfica.

### Negativas / Costes:
* **Revisión Visual Diferida:** Cuando se decida activar un idioma adicional, será necesario revisar los formularios existentes para activar su propiedad `Localizable` y ajustar el tamaño de los controles a textos más largos.

## Anexo Técnico
1. **Descarte de SQLite para textos de interfaz:** Guardar traducciones de botones o etiquetas en base de datos obliga a perder el diseñador visual de WinForms, añade consultas o cachés innecesarias y complica los scripts de migración al desplegar nuevas versiones.
2. **Actualización en caliente (WinForms):** Para cambiar de idioma sin reiniciar la aplicación, los formularios heredarán de un `BaseForm` suscrito al evento `LanguageChanged` de `ILocalizationService`, aplicando los recursos dinámicamente mediante `ComponentResourceManager` y métodos de extensión.

### Código de Ejemplo en C# (Contratos y Extensión UI)

```csharp
// En ERP.Infrastructure.Common (Sin dependencias de WinForms)
public interface ILocalizationService
{
    string CurrentLanguage { get; }
    event Action LanguageChanged;
    void SetLanguage(string cultureCode);
}

// En ERP.Views.WinForms.UI (Método de extensión para refrescar formularios)
public static class FormLocalizationExtensions
{
    public static void ApplyLocalization(this Form form)
    {
        var resources = new ComponentResourceManager(form.GetType());
        resources.ApplyResources(form, "\$this");
        ApplyToControls(form.Controls, resources);
    }

    private static void ApplyToControls(Control.ControlCollection controls, ComponentResourceManager resources)
    {
        foreach (Control control in controls)
        {
            resources.ApplyResources(control, control.Name);
            if (control.HasChildren)
                ApplyToControls(control.Controls, resources);
        }
    }
}
```
