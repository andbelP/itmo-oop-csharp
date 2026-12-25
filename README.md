# ITMO OOP Course — C# / .NET

Lab projects from the **Object-Oriented Programming** course at ITMO University (fall 2026, completed).

Public copy of the course repository. **Stack:** C# / .NET 10, xUnit, `Microsoft.Extensions.DependencyInjection`.

Each lab is a domain simulation focused on OOP design principles (**SOLID**, **GRASP**) and design patterns. Labs 1–4 are on `master`; **Lab 5 lives in the `task5` branch**.

## Labs

### Lab 1 — Moon Mining Inc. (`src/Lab1`)
Space-mining fleet simulation: ships travel asteroid belts with obstacles, mine and process ore, fulfil delivery contracts.
- Immutable domain models (minerals, ores, ships, fleets, contracts) with full validation
- Contract fulfilment strategies and profit calculation
- Scenario tests with xUnit (`tests/Lab1.Tests`)

### Lab 2 — Planetary Colony (`src/Lab2`)
Colony economy: buildings, resource extraction and multi-tier production recipes (P0 → P1 → P2).
- **Abstract Factory** — planet-specific building factories (Barren, Lava, Temperate)
- **Prototype** — building cloning
- **Builder** — step-by-step colony construction

### Lab 3 — Production Calculator (`src/Lab3`)
Production cost calculator for a galactic market.
- **Hexagonal architecture (Ports & Adapters)** — domain core isolated behind `ICostIndexSource` / `IMarketPriceSource` ports
- **Adapter** — external market data sources (`GalacticApiSource`)
- **Decorator / Proxy** — logging and caching of external requests

### Lab 4 — Fleet Operations (`src/Lab4`)
Fleet command and control.
- **Chain of Responsibility** — order chains (fleet jump, disrupt engine, assign squadron)
- **Visitor** — fleet statistics (ship count, total tonnage, callsigns)
- **Mediator** — message exchange between headquarters and fleets, operation journal

### Lab 5 — Petitions (`src/Lab5`, branch `task5`)
Console application for submitting and reviewing pilots' petitions (login, open, accept/reject, summary).
- Multi-project layout: `Core` (domain + scenarios) / `Infrastructure.InMemory` / `Presentation.Console`
- CQRS-style commands and queries dispatched via a mediator
- Dependency injection with scope validation
- Scenario tests with xUnit (`tests/Lab5.Tests`)

## Repository layout

```
src/        Lab1–Lab4 single-project labs (Models / Calculations)
            Lab5 (branch task5): App, Core, Infrastructure.InMemory, Presentation.Console
tests/      xUnit test projects for each lab
```

Branches `task3`, `task4`, `task5` reflect the lab-by-lab workflow: each lab was developed on its own branch; labs 1–3 were merged into `master` via pull requests, Lab 4 was fast-forwarded, Lab 5 remains on `task5`.
