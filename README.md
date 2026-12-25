# ITMO OOP Course — C# / .NET

Object-Oriented Programming course at ITMO University (fall 2026). **C# / .NET 10, xUnit.**

Each lab is a domain simulation focused on a specific set of OOP techniques and design patterns.

## Lab 1 — Moon Mining Inc. (`src/Lab1`)
Space-mining fleet simulation: ships travel asteroid belts, mine and process ore, fulfil delivery contracts.

*Foundations: immutable domain models, inheritance, polymorphism.*
- Immutable domain entities as `record`s: minerals, ores, ships, fleets, stations, contracts
- Inheritance hierarchies: `Ship` → `Prospect` / `Venture` / `Epithal`, `Contract` → `TimeContract` / `VolumeContract`
- **Strategy** — `IHoldingStrategy`: shared vs separated cargo holds
- Invariant validation with result objects (`ContractValidationResult`)

## Lab 2 — Planetary Colony (`src/Lab2`)
Colony economy: buildings, resource extraction, multi-tier production recipes (P0 → P1 → P2).

*Creational patterns:*
- **Abstract Factory** — planet-specific building factories: `BarrenFactory`, `LavaFactory`, `TemperateFactory`
- **Prototype** — `IPrototype<T>` cloning of buildings
- **Builder** — step-by-step colony construction (`IColonyBuilder`)

## Lab 3 — Production Calculator (`src/Lab3`)
Production cost calculator for a galactic market, wired to an external market API.

*Structural patterns:*
- **Adapter** — `CostIndexSourceAdapter` / `MarketPriceSourceAdapter` wrap the external `GalacticApiSource`
- **Decorator** — `LoggingCostIndexSource` / `LoggingMarketPriceSource` add logging
- **Proxy** — `CachedCostIndexSource` / `CachedMarketPriceSource` add caching

## Lab 4 — Fleet Operations (`src/Lab4`)
Fleet command and control: pirate and victim fleets, order chains, statistics, headquarters.

*Behavioural patterns:*
- **Chain of Responsibility** — order chains: fleet jump, disrupt engine, assign squadron
- **Visitor** — fleet statistics: `ShipCountVisitor`, `TotalTonnageVisitor`, `CallsignsVisitor`
- **Mediator** — `Headquarters` routes messages between fleets (`IFleetMessageReceiver`)
- **Strategy** — pirate target selection: `HighestPriceFirstStrategy` / `LowestTonnageFirstStrategy`

## Lab 5 — Petitions (`src/Lab5`)
Console application for submitting and reviewing pilots' petitions (login, open, accept / reject, summary).

*Hexagonal architecture (Ports & Adapters):*
- `Core` — domain, repository **ports** (`IPetitionRepository`, `IPilotRepository`) and scenario handlers
- `Infrastructure.InMemory` — **adapters** implementing the repositories
- `Presentation.Console` — console UI; `App` — composition root with dependency injection
- CQRS-style commands and queries dispatched via a mediator
