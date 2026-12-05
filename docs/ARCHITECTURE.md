# 📘 Manual de Arquitectura en .NET

[Project Root]/
├── src/              			# Contiene todo de código fuente
│   ├── ERP.Application/  		# Lógica de Negocio e implantancion de Servicios
│   │   ├── DemoSetup/       		# Servicio de Auto-Instalacion de Base de Datos.
│   │   ├── Authentication/          	# Servicio de Autenticación de Usuario.
│   │   ├── Security/       		# Hash
│   │   ├── Common/       		# Definicion OperationResult, Interfaces de Servicios
│   │   ├── Messaging/       		# POCO mensajeria
│   │   └── Modules/       		# Vertical Slides
│   │   	└── Nas/        	# Backend /Servicio, /dto, /Repositorio (Interface)
│   │   	└── Rol/        	# Backend /Servicio, /dto, /Repositorio (Interface)
│   │   	└── Tasks/        	# Backend /Servicio, /dto, /Repositorio (Interface)
│   │   	└── Users/        	# Backend /Servicio, /dto, /Repositorio (Interface)
│   ├── ERP.Domain/           		# Dominio, Negocio
│   ├── ERP.Infrastructure/             #
│   │   ├── ERP.Infrastructure.Common/  # Servicios y lógica de utilidad
│   │   ├── ERP.Infrastructure.Services/# Servicios a nivel físico
│   │   ├── ERP.Infrastructure.Sqlite/  # Repositorio
│   ├── ERP.Views/			# 
│   │   ├── ERP.Views.Presenter/	# Presenters de la Aplicacion
│   │   ├── ERP.Views.WinForms.UI/     	# Vistas de la Aplicacion
│   │   └── ERP.Views.ViewModel.UI/    	# (Sin Uso, prevision MVVM)
├── docs/                 		# 
│   ├── adr/				# Decisiones ADR
│   └── research/			# Documentacion y Ejemplos
├── tests/				# 
│   ├── ERP.Application.Tests/		# Tests xUnit de Aplicacion
│   └── ERP.Infrastructure.DBTest/	# Base de datos de pruebas (Sin uso)
├── .github/              		# GitHub
├── .gitignore            		# 
├── README.md             		# Project overview and quick start guide
└── architecture.md       		# Este Documento


2. Ciclo de Vida del Dato: Del Disco a la Memoria RAM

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


1. Persistencia Estática: El archivo appsettings.json es exclusivamente texto plano en almacenamiento secundario. Es accedido una única vez durante la inicialización del sistema en el método Main. El descriptor del archivo en disco se cierra inmediatamente después del parsing.
2. Mapeo a POO e Intervención del JIT: Los datos planos estructurados en el JSON se transforman en memoria RAM en instancias de objetos de C# mediante el compilador Just-In-Time (JIT). Esto dota a las configuraciones de comportamiento de objetos (métodos, propiedades fuertemente tipadas y lógica interna).
3. Optimización mediante Ciclos de Vida Singleton: Al registrar estas clases de dominio o cadenas de conexión bajo el ciclo de vida Singleton en el contenedor de DI, se garantiza que la instancia residirá de forma inmutada en la memoria RAM. El acceso a los parámetros de configuración se reduce de una escala de milisegundos (lectura mecánica de disco) a nanosegundos (puntero directo en memoria RAM).


# ⚡ Bloque 2: El Ciclo de Vida en Ejecución (Peticiones del Usuario en el ERP)

Mientras que el arranque de la aplicación (Main) ocurre una sola vez para inicializar infraestructura e inyectar configuraciones estáticas, la lógica operativa del ERP funciona bajo demanda cada vez que un usuario realiza una acción en la interfaz.

1. El Flujo Unidireccional de una Operación

La ejecución de cualquier requerimiento (p. ej., "Guardar Factura") sigue un camino estrictamente jerárquico, donde el Core nunca conoce los detalles técnicos de almacenamiento:


[ Capa de Vista (WinForms.UI) ]
           │ 
           │ 1. Captura el evento de la pantalla (Clic del usuario)
           ▼
[ ERP.Views.Controller ]
           │ 
           │ 2. Extrae los datos y los empaqueta en un DTO ligero
           ▼
[ ERP.Application (Casos de Uso) ]
           │ 
           │ 3. Valida reglas, calcula negocio y orquesta el flujo
           ▼
[ ERP.Domain (Interfaces R/W) ] ◄──┐
           │                                │ 4. Invoca persistencia
           ▼ (Resolución en Ejecución)       │    mediante contratos puros
[ ERP.Infrastructure.Sqlite ] ──────────────┘
             5. Ejecuta ADO.NET nativo y consultas SQL directas en disco


2. Gestión Dinámica de Memoria: Estrategias Transient y Scoped

A diferencia de los parámetros de configuración inmutables (Singleton), las peticiones a la base de datos cambian continuamente. Para estas capas operativas implementamos ciclos de vida dinámicos:
• Transient (Transitorio): El contenedor de DI fabrica una nueva instancia del servicio cada vez que es requerido. Es el ciclo de vida por excelencia para los Casos de Uso (ERP.Application) y los Controladores, garantizando que cada flujo empiece limpio y libre de estados residuales de ejecuciones anteriores.
• Scoped (Por Ámbito o Contexto): Mantiene una única instancia viva a lo largo de una misma transacción o ciclo de vida de la petición. Es la configuración obligatoria para gestionar la conexión del motor de base de datos (DbConnection o el contexto ADO.NET), asegurando que los canales de comunicación con SQLite se mantengan abiertos eficientemente durante la operación y se cierren de forma atómica al finalizar.


# 🧠 Bloque 3: Diseño de Software

Fase de Arranque e Infraestructura

1. El JSON es solo texto en el disco: Su única misión es proveer los datos de configuración iniciales al arrancar la aplicación en el Main. Una vez completado el arranque, el disco no se vuelve a consultar para configuraciones.
2. El JIT le da vida en memoria: El texto plano se convierte en objetos reales de la Programación Orientada a Objetos (POO). El JSON define los datos; tus clases de dominio aportan la lógica y la inteligencia.
3. La DI es un juego de constructores: Las clases internas renuncian al control de instanciación. No ejecutan sentencias new() para obtener infraestructura; extienden sus constructores exigiendo recibir los componentes ya preparados desde el exterior.
4. El Main es el único dueño del new() (La Frontera): El punto de entrada de la aplicación (Main) asume la responsabilidad exclusiva de orquestar, instanciar y ensamblar las dependencias del sistema como piezas de un engranaje. Cruzada esta frontera de inicialización, los componentes de software operan bajo total desacoplamiento.

Fase de Flujo y Ejecución del ERP

5. La UI solo habla en DTOs: Las pantallas (WinForms) nunca manipulan entidades de base de datos directas. El controlador traduce los campos de texto en un DTO (Data Transfer Object) ligero y agnóstico antes de delegarlo hacia el Core.
6. Application no sabe de dónde vienen los datos: ERP.Application recibe un contrato de interfaz (ej. IFacturaRepository) en su constructor. No le importa si los datos residen en un SQLite local, en una API en la nube o en una lista en memoria. Ella solo sabe que el contrato expone un método ejecutable.
7. Sqlite es un obrero silencioso: El proyecto ERP.Infrastructure.Sqlite está aislado. Únicamente implementa las abstracciones de Domain, abre la conexión a la base de datos de manera eficiente, ejecuta los comandos nativos de ADO.NET y mapea los resultados hacia arriba sin contaminar las capas de negocio con su sintaxis SQL.




