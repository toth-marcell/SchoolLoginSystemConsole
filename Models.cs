using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SchoolLoginSystemConsole
{
    internal class Subject
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
    internal class User
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
    internal class Message(string? msg, bool success = true)
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; } = msg;
        public bool Success { get; set; } = success;
    }
    internal class LoginBody(string name, string password)
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = name;
        [JsonPropertyName("password")]
        public string Password { get; set; } = password;
    }
}
