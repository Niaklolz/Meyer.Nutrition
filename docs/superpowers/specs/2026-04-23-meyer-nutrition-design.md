# Meyer.Nutrition — Design Specification

**Date:** 2026-04-23  
**Stack:** .NET 10 · Blazor Web App · ASP.NET Core Identity · OR-Tools · PostgreSQL · MongoDB · .NET Aspire  
**Architecture:** Modular Monolith · Clean Architecture · DDD · CQRS (MediatR)

---

## 1. Vue d'ensemble

Meyer.Nutrition est une application web de gestion de repas pour sportifs. Elle génère des plans alimentaires hebdomadaires optimisés via l'algorithme Simplex (Google OR-Tools), adaptés au profil de chaque athlète (sport, intensité, objectif nutritionnel).

### Utilisateurs

| Rôle | Capacités |
|------|-----------|
| **Athlete** | Gère son profil, consulte et suit ses plans hebdomadaires |
| **Coach** | Gère plusieurs athlètes, génère et ajuste leurs plans |
| **Admin** | Gère la base d'aliments, les utilisateurs |

### Authentification

ASP.NET Core Identity avec :
- Login email / mot de passe
- OAuth Google (login social)
- Rôles : `Admin`, `Coach`, `Athlete`

---

## 2. Architecture globale

### Approche : Monolithe Modulaire

Un seul déployable découpé en 4 modules métier autonomes (Bounded Contexts DDD). Les modules ne se référencent pas directement — ils communiquent via Domain Events publiés par MediatR.

### Structure de la solution

```
Meyer.Nutrition.sln
│
├── src/
│   ├── AppHost/
│   │   └── Meyer.Nutrition.AppHost           # Aspire : orchestration PostgreSQL, MongoDB, Web
│   ├── ServiceDefaults/
│   │   └── Meyer.Nutrition.ServiceDefaults   # OpenTelemetry, health checks, service discovery
│   │
│   ├── Web/
│   │   └── Meyer.Nutrition.Web               # Blazor Web App (.NET 10)
│   │
│   ├── Modules/
│   │   ├── UserManagement/
│   │   │   ├── Meyer.Nutrition.UserManagement.Domain
│   │   │   ├── Meyer.Nutrition.UserManagement.Application
│   │   │   └── Meyer.Nutrition.UserManagement.Infrastructure
│   │   ├── FoodDatabase/
│   │   │   ├── Meyer.Nutrition.FoodDatabase.Domain
│   │   │   ├── Meyer.Nutrition.FoodDatabase.Application
│   │   │   └── Meyer.Nutrition.FoodDatabase.Infrastructure
│   │   ├── OptimizationEngine/
│   │   │   ├── Meyer.Nutrition.OptimizationEngine.Domain
│   │   │   ├── Meyer.Nutrition.OptimizationEngine.Application
│   │   │   └── Meyer.Nutrition.OptimizationEngine.Infrastructure
│   │   └── MealPlanning/
│   │       ├── Meyer.Nutrition.MealPlanning.Domain
│   │       ├── Meyer.Nutrition.MealPlanning.Application
│   │       └── Meyer.Nutrition.MealPlanning.Infrastructure
│   │
│   └── Shared/
│       └── Meyer.Nutrition.SharedKernel      # Abstractions, Value Objects communs
│
└── tests/
    ├── UnitTests/
    └── IntegrationTests/
```

### Flux de données

```
Blazor (Web) → MediatR (CQRS) → Application Layer → Domain → Infrastructure
                                                           ↕
                                                    PostgreSQL / MongoDB
```

---

## 3. Modèle de domaine (DDD)

### Module UserManagement

**Aggregates**
- `AthleteProfile` — UserId, Sport, Intensity, Objective, BodyMetrics, EnergyNeeds
- `CoachProfile` — UserId, Athletes[]

**Value Objects**
- `BodyMetrics` — Weight, Height, BMI (calculé)
- `EnergyNeeds` — TDEE calculé depuis le profil

**Enums**
- `SportType` : Endurance, Strength, TeamSport, Martial, Other
- `TrainingIntensity` : Low, Moderate, High, Elite
- `NutritionObjective` : WeightLoss, MuscleGain, Maintenance, Endurance

---

### Module FoodDatabase

**Aggregates**
- `Food` — FoodId, Name, Source, NutritionalValues

**Value Objects**
- `NutritionalValues` — Calories, Proteins, Carbs, Fats, Fiber, Micronutrients
- `FoodSource` — OpenFoodFacts | Custom
- `Serving` — Quantity, Unit

**Sources de données**
- Import depuis OpenFoodFacts (API publique)
- Ajout manuel d'aliments personnalisés par Admin ou Coach

---

### Module OptimizationEngine

**Aggregates**
- `OptimizationRequest` — RequestId, AthleteProfileId, Constraints, Status
- `OptimizationResult` — ResultId, RequestId, GeneratedPlan, Score

**Value Objects**
- `NutritionalConstraints` — MinCalories, MaxCalories, MinProtein, TargetMacroRatios
- `OptimizationStatus` — Pending, Running, Completed, Failed

**Moteur**
Google OR-Tools (`Google.OrTools` NuGet) via Linear Programming (Simplex).

Entrées :
- Objectif calorique journalier (depuis TDEE de l'athlète)
- Ratios macros cibles (protéines, glucides, lipides)
- Liste des aliments disponibles
- Nombre de repas par jour

Sortie :
- Quantités optimisées de chaque aliment par repas
- Score nutritionnel du plan généré

---

### Module MealPlanning

**Aggregates**
- `WeeklyPlan` — PlanId, AthleteId, CoachId?, Week, DailyPlans[]
- `DailyPlan` — Day, Meals[]
- `Meal` — MealType, FoodItems[], TotalNutrition

**Enums**
- `MealType` : Breakfast, MorningSnack, Lunch, AfternoonSnack, Dinner

---

### SharedKernel

```
Interfaces :   ICommand, IQuery, ICommandHandler<T>, IQueryHandler<T,R>
               IDomainEvent, IAggregateRoot, IRepository<T>
Value Objects: UserId, Quantity
```

---

## 4. CQRS avec MediatR

### Commands (écriture → PostgreSQL)

| Command | Module |
|---------|--------|
| `CreateAthleteProfileCommand` | UserManagement |
| `AssignAthleteToCoachCommand` | UserManagement |
| `AddCustomFoodCommand` | FoodDatabase |
| `ImportFoodsFromOpenFoodFactsCommand` | FoodDatabase |
| `GenerateMealPlanCommand` | OptimizationEngine |
| `SaveWeeklyPlanCommand` | MealPlanning |

### Queries (lecture → PostgreSQL ou MongoDB)

| Query | Source |
|-------|--------|
| `GetAthleteProfileQuery` | PostgreSQL |
| `GetFoodListQuery` | PostgreSQL |
| `GetWeeklyPlanQuery` | PostgreSQL |
| `GetAthleteNutritionalSummaryQuery` | PostgreSQL |
| `GetOptimizationHistoryQuery` | MongoDB |

### Domain Events (communication inter-modules)

| Événement | Producteur | Consommateur |
|-----------|-----------|--------------|
| `AthleteProfileCreated` | UserManagement | OptimizationEngine |
| `AthleteProfileUpdated` | UserManagement | OptimizationEngine |
| `MealPlanGenerated` | OptimizationEngine | MealPlanning |
| `FoodDatabaseUpdated` | FoodDatabase | OptimizationEngine |

---

## 5. Infrastructure

### PostgreSQL (EF Core 10)

Tables principales :
- `Users`, `AthleteProfiles`, `CoachProfiles`
- `Foods`, `NutritionalValues`
- `WeeklyPlans`, `DailyPlans`, `Meals`, `MealFoodItems`

### MongoDB

Collections :
- `optimization_results` — résultats bruts OR-Tools
- `optimization_history` — historique des plans générés par athlète
- `audit_logs` — actions utilisateurs

### .NET Aspire

`AppHost` orchestre tous les composants :

```csharp
var postgres = builder.AddPostgres("postgres")
                      .AddDatabase("meyer-nutrition-db");

var mongo = builder.AddMongoDB("mongodb")
                   .AddDatabase("meyer-nutrition-logs");

builder.AddProject<Meyer_Nutrition_Web>("web")
       .WithReference(postgres)
       .WithReference(mongo);
```

`ServiceDefaults` injecté dans tous les projets : OpenTelemetry, health checks, service discovery.

---

## 6. Interface Blazor Web App

### Render modes par page

| Page | Mode | Raison |
|------|------|--------|
| `/login` | Static SSR | Pas d'interactivité nécessaire |
| `/dashboard` | Interactive Server | Données temps réel, rôle conditionnel |
| `/profile` | Interactive Server | Formulaire avec logique métier |
| `/foods` | Static SSR | Liste en lecture |
| `/foods/add` | Interactive Server | Formulaire + import OpenFoodFacts |
| `/plans` | Static SSR | Liste en lecture |
| `/plans/generate` | Interactive Auto | Lancement OR-Tools + visualisation résultat |
| `/plans/{id}` | Interactive Auto | Affichage riche plan hebdomadaire |
| `/coach/athletes` | Interactive Server | Gestion liste athlètes |

### Composants principaux

- `WeeklyPlanGrid` — grille 7 jours avec repas
- `NutritionSummaryCard` — macros / calories visuels
- `OptimizationProgressBar` — feedback pendant OR-Tools
- `FoodSearchAutocomplete` — recherche aliments en temps réel

---

## 7. Tests

### Tests unitaires (xUnit + FluentAssertions + Moq)

- `OptimizationEngine.Tests` — logique Simplex, contraintes nutritionnelles
- `Domain.Tests` — Value Objects, règles métier, Domain Events
- `Application.Tests` — Command/Query Handlers

### Tests d'intégration (TestContainers)

- `Infrastructure.Tests` — EF Core + PostgreSQL réel
- `MongoDB.Tests` — repository MongoDB réel
- `Api.Tests` — endpoints Blazor SSR (WebApplicationFactory)

---

## 8. Déploiement

**Local (développement) :** .NET Aspire AppHost lance automatiquement PostgreSQL, MongoDB et le projet Blazor avec le dashboard de monitoring.

**Production (cible initiale) :** Docker Compose ou Azure Container Apps (support natif Aspire).

Variables d'environnement pour : chaînes de connexion DB, secrets OAuth Google, clés API OpenFoodFacts.

---

## 9. Dépendances NuGet principales

| Package | Usage |
|---------|-------|
| `MediatR` | CQRS, Domain Events |
| `Microsoft.EntityFrameworkCore` | ORM PostgreSQL |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | Driver PostgreSQL |
| `MongoDB.Driver` | Driver MongoDB |
| `Google.OrTools` | Algorithme Simplex |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Auth |
| `Microsoft.AspNetCore.Authentication.Google` | OAuth Google |
| `Aspire.Hosting` | Orchestration Aspire |
| `xunit` + `FluentAssertions` + `Testcontainers` | Tests |
