namespace Tareas;
using System;
using System.Text.Json.Serialization;
public class Tarea
    {
        [JsonPropertyName("userId")]
        public int userId { get; set; }

        [JsonPropertyName("id")]
        public int id { get; set; }

        [JsonPropertyName("title")]
        public string title { get; set; }

        [JsonPropertyName("completed")]
        public bool completed { get; set; }


}
