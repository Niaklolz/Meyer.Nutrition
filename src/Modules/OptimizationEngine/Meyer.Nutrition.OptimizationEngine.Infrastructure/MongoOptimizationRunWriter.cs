namespace Meyer.Nutrition.OptimizationEngine.Infrastructure;

public sealed class MongoOptimizationRunWriter(IMongoDatabase database) : IOptimizationRunWriter
{
    private const string CollectionName = "optimization_runs";

    public Task WriteAsync(OptimizationRunDocument document, CancellationToken cancellationToken = default)
    {
        var collection = database.GetCollection<BsonDocument>(CollectionName);
        var bson = new BsonDocument
        {
            { "_id", document.Id.ToString("N") },
            { "createdAtUtc", document.CreatedAtUtc },
            { "athleteUserId", document.AthleteUserId },
            { "resultJson", document.ResultJson }
        };

        return collection.InsertOneAsync(bson, cancellationToken: cancellationToken);
    }
}
