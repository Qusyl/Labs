using System.Text.Json.Serialization;

namespace Source.Commons;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SearchAlgorithm
{
    BFS,
    IDFS,
    HEURISTIC_1,
    HEURISTIC_2
}