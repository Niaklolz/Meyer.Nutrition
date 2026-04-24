# Plan 5 — Module MealPlanning + UI plans

> **Référence spec :** `docs/superpowers/specs/2026-04-23-meyer-nutrition-design.md` (§ MealPlanning)

**Objectif :** Introduire le bounded context **MealPlanning** avec agrégat `WeeklyPlan` (liste de `MealSlot` : jour 0–6, type de repas, aliment, calories), persistance PostgreSQL via JSON (`weekly_plans.meals_json`), commande `SaveWeeklyPlanCommand`, requête `GetWeeklyPlansForAthleteQuery`, page Blazor `/plans`.

**Contraintes :** C# / commentaires en anglais ; UI en français ; build sans avertissements ; tests domaine + handler.

---

## Carte de fichiers (implémentée)

```
src/Modules/MealPlanning/
├── Meyer.Nutrition.MealPlanning.Domain/
│   ├── Meals/ (MealType, MealSlot)
│   └── Plans/WeeklyPlan.cs
├── Meyer.Nutrition.MealPlanning.Application/
│   └── Plans/ (IWeeklyPlanRepository, SaveWeeklyPlanCommand, GetWeeklyPlansForAthleteQuery, DTOs)
└── Meyer.Nutrition.MealPlanning.Infrastructure/
    └── Persistence/ (WeeklyPlanData, MealPlanningDbContext, WeeklyPlanRepository, migrations)

tests/UnitTests/Meyer.Nutrition.MealPlanning.Tests/
```

---

## Tâches

1. **Projets** + références + `Program.cs` (`AddNpgsqlDbContext<MealPlanningDbContext>`) + `slnx`.
2. **Domaine** : invariants sur `MealSlot` et `WeeklyPlan`.
3. **Application** : sauvegarde et liste des plans par `AthleteUserId`.
4. **Infrastructure** : sérialisation JSON des repas ; index `(AthleteUserId, WeekStart)`.
5. **Web** : `Plans.razor` (liste) ; navigation.
6. **Migrations** : `dotnet ef migrations add AddWeeklyPlans --context MealPlanningDbContext`.
7. **Tests** : `MealSlot`, `SaveWeeklyPlanCommandHandler`, `GetWeeklyPlansForAthleteQueryHandler`.

---

## Statut (2026-04-23)

Implémentation MVP livrée (liste des plans, pas encore de formulaire complet de saisie hebdomadaire dans l’UI — utiliser MediatR depuis du code ou étendre la page). Migration EF générée.

**Évolutions possibles :** édition riche 7×5 repas, liaison stricte avec résultats OR-Tools, notifications inter-modules via domain events.
