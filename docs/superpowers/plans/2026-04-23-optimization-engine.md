# Plan 4 — Module OptimizationEngine (OR-Tools + MongoDB)

> **Référence spec :** `docs/superpowers/specs/2026-04-23-meyer-nutrition-design.md` (§ OptimizationEngine, MongoDB)

**Objectif :** Fournir un service d’**optimisation linéaire quotidienne** (Google OR-Tools GLOP) sur une liste d’aliments (macros pour 100 g / extrapolation depuis la portion), avec **persistance des exécutions** dans MongoDB (`optimization_runs`). Commande applicative `RunDailyOptimizationCommand` ; page Blazor `/plans/generate` pour Coach/Admin.

**Contraintes :** C# et commentaires en anglais ; UI en français ; pas d’avertissements build ; tests sur l’optimiseur et le handler (writer factice).

---

## Carte de fichiers (implémentée)

```
src/Modules/OptimizationEngine/
├── Meyer.Nutrition.OptimizationEngine.Domain/
│   └── OptimizationStatus.cs
├── Meyer.Nutrition.OptimizationEngine.Application/
│   ├── Optimization/ (OptimizationFoodInput, IDailyIntakeOptimizer, OrToolsDailyIntakeOptimizer, RunDailyOptimizationCommand, IOptimizationRunWriter)
│   └── DependencyInjection.cs
└── Meyer.Nutrition.OptimizationEngine.Infrastructure/
    ├── MongoOptimizationRunWriter.cs
    └── DependencyInjection.cs

tests/UnitTests/Meyer.Nutrition.OptimizationEngine.Tests/
```

---

## Tâches

1. **Packages** : `Google.OrTools`, `MongoDB.Driver` (CPM `Directory.Packages.props`).
2. **Optimiseur** : variables = grammes par aliment ; contraintes calories (±5 %) et protéines minimales ; objectif = maximiser les protéines.
3. **Persistance** : `MongoOptimizationRunWriter` (collection `optimization_runs`, `_id` string GUID sans tirets).
4. **Composition** : `IMongoClient` enregistré dans `Program.cs` (chaîne `ConnectionStrings:mongodb`) ; `OptimizationMongo:DatabaseName` pour le nom de base.
5. **Web** : `PlanGenerate.razor` mappe `FoodListItemDto` → `OptimizationFoodInput` (conversion via portion).
6. **Tests** : `OrToolsDailyIntakeOptimizerTests`, `RunDailyOptimizationCommandHandlerTests` avec writer factice.

---

## Statut (2026-04-23)

Code et tests intégrés. MongoDB doit être joignable pour l’insertion réelle (Aspire ou instance locale sur `mongodb://127.0.0.1:27017` en développement).

**Suite possible :** historique par athlète, contraintes lipides/glucides, corrélation avec `WeeklyPlan` (Plan 5).
