# Plan 2 — Module FoodDatabase

> **Référence spec:** `docs/superpowers/specs/2026-04-23-meyer-nutrition-design.md` (§ Module FoodDatabase, § CQRS)

**Objectif:** Introduire le bounded context **FoodDatabase** en monolithe modulaire : trois projets (Domain, Application, Infrastructure), persistance PostgreSQL via EF Core, CQRS MediatR aligné sur la spec, et une page Blazor minimale `/foods` (rôle Admin) pour lister et ajouter des aliments.

**Contraintes:** Code C# et commentaires en anglais (skill Meyer.Nutrition C#). UI utilisateur peut rester en français. Aucun avertissement compilateur. Tests unitaires sur le domaine et la logique applicative.

---

## File map (cible)

```
src/Modules/FoodDatabase/
├── Meyer.Nutrition.FoodDatabase.Domain/
│   ├── Meyer.Nutrition.FoodDatabase.Domain.csproj
│   ├── Foods/
│   │   ├── Food.cs
│   │   ├── FoodId.cs
│   │   ├── FoodSource.cs
│   │   ├── NutritionalValues.cs
│   │   └── Serving.cs
│   └── GlobalUsings.cs
├── Meyer.Nutrition.FoodDatabase.Application/
│   ├── Meyer.Nutrition.FoodDatabase.Application.csproj
│   ├── DependencyInjection.cs
│   ├── Foods/
│   │   ├── AddCustomFoodCommand.cs
│   │   ├── AddCustomFoodCommandHandler.cs
│   │   ├── GetFoodListQuery.cs
│   │   ├── GetFoodListQueryHandler.cs
│   │   ├── ImportFoodsFromOpenFoodFactsCommand.cs
│   │   ├── ImportFoodsFromOpenFoodFactsCommandHandler.cs
│   │   ├── IFoodRepository.cs
│   │   ├── IOpenFoodFactsSearchClient.cs
│   │   └── FoodListItemDto.cs
│   └── GlobalUsings.cs
└── Meyer.Nutrition.FoodDatabase.Infrastructure/
    ├── Meyer.Nutrition.FoodDatabase.Infrastructure.csproj
    ├── DependencyInjection.cs
    ├── Persistence/
    │   ├── FoodDbContext.cs
    │   ├── FoodDbContextFactory.cs
    │   ├── FoodData.cs
    │   ├── FoodDataConfiguration.cs
    │   ├── FoodRepository.cs
    │   └── OpenFoodFactsSearchClient.cs
    └── GlobalUsings.cs

tests/UnitTests/Meyer.Nutrition.FoodDatabase.Tests/
├── Meyer.Nutrition.FoodDatabase.Tests.csproj
├── Domain/
│   └── NutritionalValuesTests.cs
└── Application/
    ├── FakeFoodRepository.cs
    ├── AddCustomFoodCommandHandlerTests.cs
    └── GetFoodListQueryHandlerTests.cs
```

---

## Task 1: Projets et références

- [ ] Créer `Meyer.Nutrition.FoodDatabase.Domain` (classlib) → référence `Meyer.Nutrition.SharedKernel`.
- [ ] Créer `Meyer.Nutrition.FoodDatabase.Application` (classlib) → références Domain + SharedKernel + MediatR.
- [ ] Créer `Meyer.Nutrition.FoodDatabase.Infrastructure` (classlib) → références Application + Domain + `Microsoft.EntityFrameworkCore` + `Npgsql.EntityFrameworkCore.PostgreSQL` (versions via CPM).
- [ ] Créer `Meyer.Nutrition.FoodDatabase.Tests` (xunit) → références Application + Domain + FluentAssertions.
- [ ] Ajouter les quatre projets à `Meyer.Nutrition.slnx` (dossier `src/Modules/FoodDatabase/`, `tests/UnitTests/`).
- [ ] Référencer Application + Infrastructure depuis `Meyer.Nutrition.Web`.

**Central Package Management:** ajouter dans `Directory.Packages.props` les versions EF Core / Npgsql alignées sur le reste de la solution (10.0.x).

---

## Task 2: Domaine (DDD)

- [ ] `FoodSource` : enum `OpenFoodFacts`, `Custom`.
- [ ] `FoodId` : type fort `Guid` (record ou readonly struct).
- [ ] `NutritionalValues` : calories, protéines, glucides, lipides, fibres (décimaux ≥ 0).
- [ ] `Serving` : encapsule `Quantity` du SharedKernel (portion par défaut).
- [ ] `Food` : agrégat racine (peut hériter de `AggregateRoot` du kernel si événements futurs ; sinon règles métier dans le constructeur / fabrique statique).
- [ ] Invariantes : nom non vide ; valeurs nutritionnelles cohérentes (≥ 0).

---

## Task 3: Application (CQRS)

- [ ] `IFoodRepository` : `AddAsync`, `ListOrderedByNameAsync`, optionnel `ExistsByNameAsync` pour éviter doublons simples.
- [ ] `AddCustomFoodCommand` + handler (`ICommand<Guid>` ou équivalent MediatR) : crée un `Food` avec `FoodSource.Custom`, persiste, retourne l’identifiant.
- [ ] `GetFoodListQuery` + handler (`IQuery<IReadOnlyList<FoodListItemDto>>`).
- [ ] `IOpenFoodFactsSearchClient` : abstraction recherche (terme, taille de page).
- [ ] `ImportFoodsFromOpenFoodFactsCommand` + handler : appelle le client, mappe les produits vers `Food` (`FoodSource.OpenFoodFacts`), enregistre ceux valides, retourne un résultat (nombre importé, erreurs éventuelles).
- [ ] `DependencyInjection` dans Application : enregistrer les handlers MediatR (`RegisterServicesFromAssembly`).

---

## Task 4: Infrastructure (EF Core + HTTP)

- [ ] Entité persistence `FoodData` + `FoodDataConfiguration` (table `foods`, colonnes pour nutrition et portion).
- [ ] `FoodDbContext` + `FoodDbContextFactory` (design-time, variable d’environnement `MEYER_NUTRITION_DB` ou chaîne par défaut alignée avec le Web).
- [ ] `FoodRepository` : implémente `IFoodRepository`, mapping Domain ↔ `FoodData`.
- [ ] `OpenFoodFactsSearchClient` : `HttpClient`, en-tête `User-Agent` conforme aux bonnes pratiques OFF, parse JSON minimal (`search.pl` ou API v2 selon choix d’implémentation).
- [ ] `DependencyInjection` : `AddDbContext` / intégration Aspire `AddNpgsqlDbContext<FoodDbContext>("meyer-nutrition-db")` côté hôte (Web) + enregistrement des services Infrastructure.

---

## Task 5: Web (composition racine)

- [ ] `Program.cs` : `builder.AddNpgsqlDbContext<FoodDbContext>("meyer-nutrition-db")` ; `AddFoodDatabaseApplication()` ; `AddFoodDatabaseInfrastructure()` ; étendre `AddMediatR` pour inclure l’assembly Application FoodDatabase.
- [ ] Page Blazor `Components/Pages/Foods.razor` : route `/foods`, `[Authorize(Roles = "Admin")]`, liste via `GetFoodListQuery`, formulaire minimal ou bouton pour `AddCustomFood` (MVP) et action d’import avec champ texte pour le terme de recherche OFF.

---

## Task 6: Migrations EF

- [ ] `dotnet ef migrations add AddFoods --context FoodDbContext --project ...Infrastructure --startup-project ...Web --output-dir Persistence/Migrations`
- [ ] Documenter : `dotnet ef database update` une fois PostgreSQL disponible (Aspire ou local).

---

## Task 7: Tests

- [ ] Tests domaine sur `NutritionalValues` (valeurs négatives, etc.).
- [ ] Tests handlers avec `FakeFoodRepository` (sans base réelle).
- [ ] `dotnet test` sur la solution : 0 échec.

---

## Task 8: Git / PR

- [ ] Branche `feature/food-database` (skill feature-workflow).
- [ ] Commit(s) en anglais ; PR vers `dev` quand la branche distante existe (sinon merge local documenté par l’équipe).

---

## Dépendances avec les autres plans

- **Plan 3 (UserManagement)** pourra lier Coach/Athlete aux aliments personnalisés.
- **Plan 4 (OptimizationEngine)** consommera la liste d’aliments via requêtes dédiées.

---

## Critères de fin pour le Plan 2

1. `dotnet build Meyer.Nutrition.slnx` sans avertissement.
2. Tous les tests (SharedKernel + FoodDatabase) au vert.
3. Table `foods` migrée (schéma Identity inchangé sur `ApplicationDbContext`).
4. Page `/foods` fonctionnelle pour un utilisateur **Admin** (après attribution du rôle).

---

## Statut (dépôt local, 2026-04-23)

Les critères ci-dessus sont remplis dans le dépôt : intégration Web (`FoodDbContext`, MediatR, `/foods`), migration `AddFoods`, tests domaine + handlers (y compris import OFF avec client factice). Étapes manuelles : `dotnet ef database update`, données réelles Open Food Facts, rôle **Admin** sur un compte test.

**Plans suivants documentés et implémentés :** voir `2026-04-23-user-management.md`, `2026-04-23-optimization-engine.md`, `2026-04-23-meal-planning.md`.
