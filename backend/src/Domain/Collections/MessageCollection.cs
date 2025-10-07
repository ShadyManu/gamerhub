using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain.Collections;

public class MessageCollection
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string Id { get; init; }
    public required string SessionId { get; init; }
    public required List<string> UserIds { get; init; } = [];
    public required List<Message> Messages { get; init; } = [];
}