# Modern ERP Blueprint — Clean Architecture in .NET 9

> *"What is simple and well-structured for the developer ends up being reliable and effortless for the client."*

---

## 🎯 Engineering Philosophy

I have been building full-stack enterprise software since **before the year 2000**. Across decades of evolving frameworks, one rule has never changed: **maintainability and low coupling beat quick hacks every single time.**

This repository is an enterprise ERP blueprint built from the ground up in **.NET 9** to demonstrate how legacy desktop environments (WinForms MDI) can be engineered with strict architectural discipline, zero UI-to-database coupling, and full test coverage.

---

## 🖥️ UI Preview & Live Flow

![Modern ERP MDI Workspace](docs/ui-preview.png)

*(Drop your 20s `demo.mp4` right below this line when editing on GitHub)*

---

## 🏗️ Architecture & Engineering Standards

Instead of burying business rules inside form events, the solution is strictly decoupled across **9 modular projects** following **Clean Architecture** and the **Model-View-Presenter (MVP)** pattern:

```text
├── Core/
│   ├── Domain          # Enterprise entities, domain rules & contracts (zero external dependencies)
│   └── Application     # Use Cases, segregated read/write services (CQRS-lite) & DTOs
├── Infrastructure/
│   ├── Sqlite          # Native ADO.NET & parameterized SQL repositories for predictable throughput
│   └── Services        # Session context, system diagnostics & infrastructure adapters
└── Presentation/
    ├── Presenter       # Sealed MVP presenters with strict constructor Dependency Injection
    └── Views           # WinForms MDI desktop shell & ViewModels completely decoupled from business logic
```

### Key Technical Highlights
* **Zero-ORM Overhead:** Built on native **ADO.NET** and parameterized **SQLite/SQL** for minimal memory footprint, deterministic execution, and full control over queries.
* **Automated Test Suite:** Backed by unit and integration tests covering repositories, application services, and MVP presenters.
* **High Maintainability Metrics:** Strict adherence to SOLID principles, interface segregation (`IUserReadService` / `IUserWriteService`), and high code maintainability scores.
* **Self-Bootstrapping Diagnostics:** Includes a system monitor startup sequence that verifies database integrity and initializes schema/seed data on the fly.

---

## 🤝 Let's Connect

I specialize in **bringing structure, clean architecture, and reliability** to complex .NET codebases—keeping engineering standards high while making day-to-day collaboration smooth for the whole team.

**Currently open to Senior / Tech Lead .NET opportunities across Spain (remote or open to relocation).**


*   **LinkedIn:** [Carlos De Dios Vergara](https://www.linkedin.com/in/carlos-de-dios-vergara-823b15351) 
*   **Email:** cdedios1973@gmail.com