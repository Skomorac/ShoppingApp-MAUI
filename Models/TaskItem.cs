using Newtonsoft.Json;

namespace ShoppingApp.Models;

public class TaskItem
{
    // Ovi property-ji moraju odgovarati poljima iz tvog GraphQL schema.js
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;
    [JsonProperty("completed")]
    public bool Completed { get; set; }
    [JsonProperty("userId")]
    public string UserId { get; set; } = string.Empty;

    // Pošto GraphQL schema koristi String za datume, ovdje koristimo string
    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
}