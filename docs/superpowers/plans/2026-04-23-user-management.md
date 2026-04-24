# Plan 3 — Module UserManagement

> **Référence spec :** `docs/superpowers/specs/2026-04-23-meyer-nutrition-design.md` (§ Module UserManagement, § CQRS)

**Objectif :** Introduire le bounded context **UserManagement** : profil athlète (sport, intensité, objectif, morphométrie), estimation TDEE (Mifflin–St Jeor + facteur d’activité), assignation coach → athlète, persistance PostgreSQL (EF Core), exposition Blazor (`/profile`, `/coach/athletes`).

**Contraintes :** Identifiants et commentaires C# en anglais ; UI utilisateur en français ; zéro avertissement compilateur ; tests unitaires sur le domaine et les handlers applicatifs.

---

## Carte de fichiers (implémentée)

```
src/Modules/UserManagement/
├── Meyer.Nutrition.UserManagement.Domain/
│   ├── Profiles/ (SportType, TrainingIntensity, NutritionObjective, BodyMetrics, EnergyNeeds, AthleteProfile)
│   └── GlobalUsings.cs
├── Meyer.Nutrition.UserManagement.Application/
│   ├── Profiles/ (commands, queries, DTOs, IAthleteProfileRepository)
│   └── DependencyInjection.cs
└── Meyer.Nutrition.UserManagement.Infrastructure/
    ├── Persistence/ (AthleteProfileData, UserManagementDbContext, repository, migrations)
    └── DependencyInjection.cs

tests/UnitTests/Meyer.Nutrition.UserManagement.Tests/
```

---

## Tâches

1. **Projets** : Domain / Application / Infrastructure + tests ; références SharedKernel + MediatR + EF Npgsql ; enregistrement dans `Program.cs` et `Meyer.Nutrition.slnx`.
2. **Domaine** : agrégat `AthleteProfile`, VO `BodyMetrics`, `EnergyNeeds.EstimateTdee`, enums spec.
3. **Application** : `UpsertAthleteProfileCommand`, `AssignAthleteToCoachCommand`, `GetAthleteProfileByUserIdQuery`, `GetAthletesForCoachQuery` + handlers.
4. **Infrastructure** : table `athlete_profiles`, `UserManagementDbContext`, `AthleteProfileRepository`.
5. **Web** : pages `Profile.razor`, `CoachAthletes.razor` ; navigation `NavMenu`.
6. **Migrations** : `dotnet ef migrations add AddAthleteProfiles --context UserManagementDbContext`.
7. **Tests** : `BodyMetrics`, `EnergyNeeds`, `UpsertAthleteProfileCommandHandler`.

---

## Statut (2026-04-23)

Implémentation présente dans le dépôt : build + tests unitaires au vert ; migration EF générée. Vérifier `dotnet ef database update` avec PostgreSQL disponible.

**Dépendances :** Plan 2 (aliments pour scénarios coach) ; Plan 4–5 pour chaîner optimisation et plans hebdomadaires.
