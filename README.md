# ITMO OOP Course — C# / .NET

Lab projects from the **Object-Oriented Programming** course at ITMO University (fall 2026, completed).

Public copy of the course repository. **Stack:** C# / .NET 10, xUnit, `Microsoft.Extensions.DependencyInjection`.

Each lab is a domain simulation built around a specific set of OOP techniques and design patterns. Labs 1–4 are on `master`; **Lab 5 lives in the `task5` branch**.

## Labs

### Lab 1 — Moon Mining Inc. (`src/Lab1`)
Space-mining fleet simulation: ships travel asteroid belts, mine and process ore, fulfil delivery contracts.

*Foundations: immutable domain models, inheritance, polymorphism.*
- Immutable domain entities as `record`s: minerals, ores, ships, fleets, stations, contracts
- Inheritance hierarchies: `Ship` → `Prospect` / `Venture` / `Epithal`, `Contract` → `TimeContract` / `VolumeContract`
- **Strategy** — `IHoldingStrategy`: shared vs separated cargo holds
- Invariant validation with result objects (`ContractValidationResult`)

### Lab 2 — Planetary Colony (`src/Lab2`)
Colony economy: buildings, resource extraction, multi-tier production recipes (P0 → P1 → P2).

*Creational patterns:*
- **Abstract Factory** — planet-specific building factories: `BarrenFactory`, `LavaFactory`, `TemperateFactory`
- **Prototype** — `IPrototype<T>` cloning of buildings
- **Builder** — step-by-step colony construction (`IColonyBuilder`)

### Lab 3 — Production Calculator (`src/Lab3`)
Production cost calculator for a galactic market, wired to an external market API.

*Structural patterns (see `Calculations/MarketData/`):*
- **Adapter** — `CostIndexSourceAdapter` / `MarketPriceSourceAdapter` wrap the external `GalacticApiSource`
- **Decorator** — `LoggingCostIndexSource` / `LoggingMarketPriceSource` add logging
- **Proxy** — `CachedCostIndexSource` / `CachedMarketPriceSource` add caching

### Lab 4 — Fleet Operations (`src/Lab4`)
Fleet command and control: pirate and victim fleets, order chains, statistics, headquarters.

*Behavioural patterns:*
- **Chain of Responsibility** — order chains: fleet jump, disrupt engine, assign squadron
- **Visitor** — fleet statistics: `ShipCountVisitor`, `TotalTonnageVisitor`, `CallsignsVisitor`
- **Mediator** — `Headquarters` routes messages between fleets (`IFleetMessageReceiver`)
- **Strategy** — pirate target selection: `HighestPriceFirstStrategy` / `LowestTonnageFirstStrategy`

### Lab 5 — Petitions (`src/Lab5`, branch `task5`)
Console application for submitting and reviewing pilots' petitions (login, open, accept / reject, summary).

*Hexagonal architecture (Ports & Adapters):*
- `Core` — domain, repository **ports** (`IPetitionRepository`, `IPilotRepository`) and scenario handlers
- `Infrastructure.InMemory` — **adapters** implementing the repositories
- `Presentation.Console` — console UI; `App` — composition root with dependency injection
- CQRS-style commands and queries dispatched via a mediator

## Tests

Each lab has an xUnit test project in `tests/` — 91 tests in total (Lab 1: 23, Lab 2: 27, Lab 3: 14, Lab 4: 14, Lab 5: 13), all passing.

## Repository layout

```
src/        Lab1–Lab4 single-project labs (Models / Calculations)
            Lab5 (branch task5): App, Core, Infrastructure.InMemory, Presentation.Console
tests/      xUnit test projects for each lab
```

Branches `task3`, `task4`, `task5` reflect the lab-by-lab workflow: labs 1–3 were merged into `master` via pull requests, Lab 4 was fast-forwarded, Lab 5 remains on `task5`.
