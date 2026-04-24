# Meyer.Nutrition — Vue d'ensemble du projet

## Objectif

Meyer.Nutrition est une application web de planification nutritionnelle pour sportifs.
Le projet combine :

- gestion des profils athlètes (objectif, sport, intensité, mensurations),
- base alimentaire (ajout manuel + import Open Food Facts),
- optimisation nutritionnelle (OR-Tools),
- plans hebdomadaires de repas.

## Stack technique

- .NET 10
- Blazor Web App (Interactive Server)
- ASP.NET Core Identity (email/password + Google OAuth)
- EF Core 10 + PostgreSQL
- MongoDB (historique optimisation)
- MediatR (CQRS)
- .NET Aspire (AppHost + ServiceDefaults)
- xUnit + FluentAssertions + Coverlet

---

## Architecture globale

```mermaid
flowchart LR
    UI[Blazor Web App\nMeyer.Nutrition.Web] --> CQRS[MediatR / CQRS]
    CQRS --> UM[UserManagement\nDomain/Application/Infrastructure]
    CQRS --> FD[FoodDatabase\nDomain/Application/Infrastructure]
    CQRS --> OE[OptimizationEngine\nDomain/Application/Infrastructure]
    CQRS --> MP[MealPlanning\nDomain/Application/Infrastructure]

    UM --> PG[(PostgreSQL)]
    FD --> PG
    MP --> PG

    OE --> MG[(MongoDB)]
    OE --> ORT[Google OR-Tools]

    UI --> ID[ASP.NET Identity]
    ID --> PG
```

---

## Orchestration locale (Aspire)

L'application locale est orchestrée par `AppHost`:

- `postgres` + base `meyer-nutrition-db`
- `mongodb` + base `meyer-nutrition-logs`
- projet `web`

```mermaid
flowchart TD
    AH[AppHost] --> P[PostgreSQL]
    AH --> M[MongoDB]
    AH --> W[Web]
    W --> P
    W --> M
```

---

## Modules métiers

### 1) UserManagement

Responsabilités :

- création/mise à jour profil athlète,
- estimation TDEE,
- assignation coach ↔ athlète,
- consultation des athlètes d'un coach.

Éléments clés :

- `AthleteProfile`, `BodyMetrics`, `EnergyNeeds`
- `UpsertAthleteProfileCommand`
- `AssignAthleteToCoachCommand`
- `GetAthleteProfileByUserIdQuery`
- `GetAthletesForCoachQuery`

### 2) FoodDatabase

Responsabilités :

- gestion des aliments personnalisés,
- import Open Food Facts,
- listing des aliments pour les autres modules.

Éléments clés :

- `Food`, `NutritionalValues`, `Serving`
- `AddCustomFoodCommand`
- `ImportFoodsFromOpenFoodFactsCommand`
- `GetFoodListQuery`

### 3) OptimizationEngine

Responsabilités :

- optimisation des quantités alimentaires journalières selon contraintes calories/protéines,
- journalisation des runs d'optimisation en MongoDB.

Éléments clés :

- `OrToolsDailyIntakeOptimizer`
- `RunDailyOptimizationCommand`
- `MongoOptimizationRunWriter`

### 4) MealPlanning

Responsabilités :

- sauvegarde des plans hebdomadaires,
- listing des plans d'un athlète.

Éléments clés :

- `WeeklyPlan`, `MealSlot`
- `SaveWeeklyPlanCommand`
- `GetWeeklyPlansForAthleteQuery`

---

## Flux fonctionnel (haut niveau)

```mermaid
sequenceDiagram
    participant U as Utilisateur (Coach/Admin)
    participant W as Web (Blazor)
    participant M as MediatR
    participant FD as FoodDatabase
    participant OE as OptimizationEngine
    participant MP as MealPlanning

    U->>W: Ouvre /foods et alimente la base
    W->>M: AddCustomFoodCommand / ImportFoodsFromOpenFoodFactsCommand
    M->>FD: Persist foods (PostgreSQL)

    U->>W: Ouvre /plans/generate
    W->>M: RunDailyOptimizationCommand
    M->>OE: Exécute OR-Tools
    OE-->>M: Quantités optimisées
    OE->>OE: Persiste run MongoDB

    U->>W: Sauvegarde un plan hebdo
    W->>M: SaveWeeklyPlanCommand
    M->>MP: Persist weekly plan (PostgreSQL)
```

---

## Pages UI principales

- `/foods` (Admin) : gestion de la base alimentaire
- `/profile` (Athlete/Coach/Admin) : profil athlète
- `/coach/athletes` (Coach/Admin) : assignation et suivi des athlètes
- `/plans/generate` (Coach/Admin) : optimisation OR-Tools
- `/plans` (Athlete/Coach/Admin) : liste des plans hebdomadaires

---

## Persistance

### PostgreSQL (EF Core)

Migrations déjà présentes pour :

- `foods`
- `athlete_profiles`
- `weekly_plans`

### MongoDB

Collection utilisée :

- `optimization_runs` (historique des exécutions d'optimisation)

---

## Qualité et tests

- Build solution : `dotnet build Meyer.Nutrition.slnx`
- Tests unitaires : `dotnet test Meyer.Nutrition.slnx`
- Collecte couverture : `dotnet test --collect:"XPlat Code Coverage"`

Le dépôt contient des tests unitaires pour :

- SharedKernel
- FoodDatabase
- UserManagement
- OptimizationEngine
- MealPlanning

---

## Limites actuelles / prochains incréments

- workflow UI complet génération -> sauvegarde de plan à enrichir,
- historique optimisation consultable côté UI à ajouter,
- tests d'intégration (Web/EF/Mongo) à compléter,
- vérification stricte du seuil de couverture global (>= 90%).
