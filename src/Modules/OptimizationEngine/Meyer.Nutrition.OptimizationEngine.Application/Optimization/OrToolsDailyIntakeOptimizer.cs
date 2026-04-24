using Google.OrTools.LinearSolver;

namespace Meyer.Nutrition.OptimizationEngine.Application.Optimization;

public sealed class OrToolsDailyIntakeOptimizer : IDailyIntakeOptimizer
{
    public IReadOnlyDictionary<Guid, decimal> Optimize(
        IReadOnlyList<OptimizationFoodInput> foods,
        decimal targetCalories,
        decimal minProteinG,
        decimal maxGramsPerFood)
    {
        if (foods.Count == 0 || targetCalories <= 0 || minProteinG < 0 || maxGramsPerFood <= 0)
            return new Dictionary<Guid, decimal>();

        var solver = Solver.CreateSolver("GLOP");
        if (solver is null)
            return new Dictionary<Guid, decimal>();

        var variables = new Dictionary<Guid, Variable>();
        foreach (var food in foods)
        {
            var v = solver.MakeNumVar(0, (double)maxGramsPerFood, food.Name);
            variables[food.FoodId] = v;
        }

        var calMin = solver.MakeConstraint((double)(targetCalories * 0.95m), double.PositiveInfinity);
        var calMax = solver.MakeConstraint(0, (double)(targetCalories * 1.05m));
        var protMin = solver.MakeConstraint((double)minProteinG, double.PositiveInfinity);

        foreach (var food in foods)
        {
            var v = variables[food.FoodId];
            var kcalPerG = (double)(food.CaloriesPer100G / 100m);
            var protPerG = (double)(food.ProteinPer100G / 100m);
            calMin.SetCoefficient(v, kcalPerG);
            calMax.SetCoefficient(v, kcalPerG);
            protMin.SetCoefficient(v, protPerG);
        }

        var objective = solver.Objective();
        foreach (var food in foods)
        {
            var v = variables[food.FoodId];
            var protPerG = (double)(food.ProteinPer100G / 100m);
            objective.SetCoefficient(v, protPerG);
        }

        objective.SetMaximization();

        var status = solver.Solve();
        if (status is not Solver.ResultStatus.OPTIMAL and not Solver.ResultStatus.FEASIBLE)
            return new Dictionary<Guid, decimal>();

        var result = new Dictionary<Guid, decimal>();
        foreach (var food in foods)
        {
            var grams = (decimal)variables[food.FoodId].SolutionValue();
            if (grams > 0.0001m)
                result[food.FoodId] = Math.Round(grams, 2);
        }

        return result;
    }
}
