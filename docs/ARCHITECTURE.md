# 📂 Arquitectura de la Solución (TestApp)

Diagrama de dependencias y responsabilidades de los ensamblados en el proyecto.

## 📐 Mapa de la Solución

📁 Solución "TestApp"
│
├── 📁 docs (Documentación Técnica del Sistema)
│   ├── 📁 adr (Architectural Decision Records)
│   ├── 📁 research (Investigaciones previas)
│   ├── 📝 architecture.md
│   └── 📝 indice.md
│
├── 📁 tests
│   ├── 📁 ERP.Application.Tests
│   └── 📁 ERP.Infrastructure.DBTest (Sin Uso)
│
└── 📁 src 
    ├── 📁 ERP.Application (Reglas y Lógica de Negocio Pura)
    │   ├── 📂 UseCases / Services (Casos de uso del ERP)
    │   ├── 📂 DTOs / Mappers (Estructuras de datos para la UI)
    │   └── 🔗 Referencia a: ERP.Domain
    │
    ├── 📁 ERP.Domain
    │   ├── 📂 Entities (Modelos de negocio / POCOs)
    │   ├── 📂 Interfaces (Contratos de persistencia R/W)
    │   └── 🌍 Visibilidad: Núcleo aislado (No referencia a nadie)
    │
    ├── 📁 Infrastructure (Detalles Técnicos y Datos Desacoplados)
    │   ├── 🟢 ERP.Infrastructure.Common
    │   │   └── 📂 Herramientas base y utilitarios genéricos.
    │   │
    │   ├── 🟢 ERP.Infrastructure.Services
    │   │   ├── 📂 Configuración global (Mapeos JSON).
    │   │   └── 🔗 Referencia a: ERP.Infrastructure.Common
    │   │
    │   └── 🟢 ERP.Infrastructure.Sqlite (Persistencia Aislada)
    │       ├── 📂 Repository (Drivers nativos SQLite / ADO.NET)
    │       ├── 📂 Read / Write (Consultas e implementaciones concretas)
    │       └── 🔗 Referencia a: ERP.Application, ERP.Domain, ERP.Infrastructure.Services
    │
    └── 📁 ERP.Views (Interfaz de Usuario)
        ├── 🟢 ERP.Views.Presenter
        │   └── 🔗 Referencia a: ERP.Application
        ├── 🟢 ERP.Views.ViewModel.UI (Sin Uso)
        └── 🟢 ERP.Views.WinForms.UI
            └── 🔗 Referencia a: ERP.Views.Presenter


# ⚡ Bloque 2: El Ciclo de Vida en Ejecución

Mientras que el arranque de la aplicación (`Main`) ocurre una sola vez para inicializar infraestructura e inyectar configuraciones, la lógica operativa del ERP funciona bajo demanda cada vez que el usuario realiza una acción en la interfaz.

## 1. Ciclo de Vida del Dato: Del Disco a la Memoria RAM

┌────────────────────────────────────────────────────────┐
│             EL MAIN (La Frontera / Aduana)             │
│  - Lee el JSON del disco (Una sola vez)                │
│  - Registra las configuraciones en la memoria RAM      │
│  - Configura el contenedor de servicios                │
└───────────────────────────┬────────────────────────────┘
                            │ (Inyecta las piezas)
                            ▼
┌────────────────────────────────────────────────────────┐
│             MOTOR INTERNO DE LA APLICACIÓN             │
│  - Clases 100% independientes del archivo físico       │
│  - Código limpio, testeable y eficiente                │
└────────────────────────────────────────────────────────┘

* **Persistencia Estática:** El archivo `appsettings.json` es texto plano en disco. Se lee una única vez durante el arranque en el método `Main`.
* **Deserialización Tipada:** Los datos planos del JSON se mapean a objetos fuertemente tipados en memoria mediante `System.Text.Json`, listos para ser consumidos de forma segura.
* **Configuración Singleton:** Al registrar estas configuraciones y cadenas de conexión como **Singleton** en el contenedor de dependencias, la instancia reside inmutable en memoria durante toda la sesión del usuario.

## 2. El Flujo Unidireccional de una Operación

La ejecución de cualquier requerimiento (p. ej., "Guardar Factura") sigue un camino estrictamente jerárquico, donde el núcleo nunca conoce los detalles técnicos de almacenamiento:

[ Capa de Vista (WinForms.UI) ]
           │ 
           │ 1. Captura el evento de la pantalla (Clic del usuario)
           ▼
[ ERP.Views.Presenter ]
           │ 
           │ 2. Extrae los datos y los empaqueta en un DTO ligero
           ▼
[ ERP.Application (Casos de Uso) ]
           │ 
           │ 3. Valida reglas, calcula negocio y orquesta el flujo
           ▼
[ ERP.Domain (Interfaces R/W) ]        ◄──┐
           │                              │ 4. Invoca persistencia
           ▼ (Resolución en Ejecución)    │    mediante contratos puros
[ ERP.Infrastructure.Sqlite ] ────────────┘
             5. Ejecuta ADO.NET nativo y consultas SQL directas en disco

## 3. Gestión de Instancias: Singleton vs. Transient

Para mantener la aplicación ligera y evitar fugas de memoria o estados residuales en el escritorio, manejamos dos estrategias principales:

* **Singleton (Única instancia):** Se usa para configuraciones globales, cachés en memoria y servicios sin estado. Se crean una vez al arrancar y se reutilizan.
* **Transient (Transitorio):** El contenedor fabrica una nueva instancia cada vez que se solicita. Es la estrategia ideal para los **Casos de Uso** y **Presenters**, garantizando que cada operación del usuario empiece limpia y libere sus recursos (incluyendo las conexiones ADO.NET por operación) al terminar.


# 🧠 Bloque 3: Reglas de Oro del Diseño

### Fase de Arranque e Infraestructura
1. **El JSON es solo texto en disco:** Su única misión es proveer los datos iniciales al arrancar en `Main`. Después de eso, el disco no se vuelve a consultar para configuraciones.
2. **Deserialización a objetos reales:** El texto plano se convierte en clases tipadas de C#. El JSON define los datos; las clases aportan estructura y seguridad de tipos.
3. **La DI es un juego de constructores:** Las clases internas renuncian a instanciar sus dependencias (`new()`). Exigen recibirlas ya preparadas a través de su constructor.
4. **El Main es la Frontera:** El punto de entrada asume la responsabilidad exclusiva de ensamblar todas las piezas del sistema. Cruzada esta frontera, todo opera desacoplado.

### Fase de Flujo y Ejecución del ERP
5. **La UI solo habla en DTOs:** Las pantallas (WinForms) nunca manipulan entidades de dominio directamente. El Presenter traduce los controles visuales a un DTO ligero antes de enviarlo a `Application`.
6. **Application no sabe de dónde vienen los datos:** Recibe un contrato de interfaz (ej. `IFacturaRepository`) en su constructor. No le importa si los datos vienen de SQLite, una API o memoria.
7. **Sqlite es un obrero silencioso:** `ERP.Infrastructure.Sqlite` está totalmente aislado. Implementa los contratos de `Domain`, abre y cierra su conexión ADO.NET por operación y devuelve los datos mapeados sin filtrar sintaxis SQL hacia arriba.
