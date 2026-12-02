# ERP Modular en .NET 9 — Clean Architecture & MVP

"Arquitectura limpia y bajo acoplamiento aplicados a una aplicación de gestión empresarial en .NET 9."

---

## 🎯 Enfoque del proyecto

Llevo desarrollando software de gestión empresarial desde **antes del año 2000** a lo largo de distintas generaciones de tecnologías.**

Este repositorio es una base de ERP construida desde cero en **.NET 9**. El objetivo es mostrar cómo una aplicación de escritorio clásica (WinForms MDI) puede estructurarse con rigor arquitectónico, sin acoplar la interfaz a la base de datos y respaldada por pruebas automatizadas.

---

## 🖥️ Vista previa

![Entorno de trabajo ERP MDI](docs/ui-preview.png)

---

## 🏗️ Arquitectura y estructura

En lugar de mezclar lógica de negocio dentro de los eventos de los formularios, la solución está dividida en **9 proyectos modulares** siguiendo **Clean Architecture** y el patrón **Model-View-Presenter (MVP)**:

```text
├── Core/
│   ├── ERP.Domain                  # Entidades, reglas de negocio y contratos (sin dependencias externas)
│   └── ERP.Application             # Casos de uso, servicios segregados (lectura/escritura) y DTOs
├── Infrastructure/
│   ├── ERP.Infrastructure.Common   # Arranque modular, inyección de dependencias y utilidades
│   ├── ERP.Infrastructure.Services # Contexto de sesión, configuración y adaptadores del sistema
│   └── ERP.Infrastructure.Sqlite   # Repositorios nativos con ADO.NET y SQL parametrizado
├── Presenter/
│   └── ERP.Views.Presenter         # Presenters MVP desacoplados mediante inyección de dependencias
├── Views/
│   ├── ERP.Views.ViewModel.UI      # Modelos de vista y estado de presentación
│   └── ERP.Views.WinForms.UI       # Interfaz de escritorio MDI totalmente pasiva
└── Tests/
    └── ERP.Application.Tests       # Suite de pruebas unitarias y de integración
```

### Aspectos técnicos destacados
* **Acceso a datos directo (sin ORM pesado):** Implementado sobre **ADO.NET** nativo y **SQLite** con consultas parametrizadas para mantener un consumo mínimo de memoria y un control total sobre las transacciones.
* **Pruebas automatizadas:** Respaldado por **49 tests unitarios y de integración** (ejecutados en ~37 ms) que cubren repositorios, servicios de aplicación y *presenters*.
* **Mantenibilidad:** Diseño basado en principios SOLID, segregación de interfaces (`IUserReadService` / `IUserWriteService`) e índices altos de mantenibilidad en toda la solución.
* **Diagnóstico al arranque:** Secuencia inicial que verifica la integridad del entorno y prepara la base de datos automáticamente.

---

## 🤝 Contacto

Me gusta aportar **orden, arquitectura limpia y fiabilidad** a proyectos .NET, cuidando tanto la calidad técnica como el buen ambiente y la colaboración en el equipo.

**Abierto a oportunidades como Desarrollador Senior / Tech Lead .NET (preferiblemente presencial).**


*   **LinkedIn:** [Carlos De Dios Vergara](https://www.linkedin.com/in/carlos-de-dios-vergara-823b15351) 
*   **Email:** cdedios1973@gmail.com