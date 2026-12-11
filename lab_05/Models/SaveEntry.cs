using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name", Required = Required.Always)]
    public string Name { get; set; } = "";

    [JsonProperty("file", Required = Required.Always)]
    public string File { get; set; } = "";

    [JsonProperty("updatedAt", Required = Required.Always)]
    public string UpdatedAt { get; set; } = "";
}
