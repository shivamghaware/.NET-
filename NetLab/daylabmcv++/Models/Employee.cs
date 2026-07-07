using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace daylabmcv__.Models;

public partial class Employee
{
    [JsonPropertyName("Id")]
    public int Id { get; set; }

    [JsonPropertyName("Name")]
    public string? Name { get; set; }

    [JsonPropertyName("Address")]
    public string? Address { get; set; }
}
