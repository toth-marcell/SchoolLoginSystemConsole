using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SchoolLoginSystemConsole
{
    internal class API
    {
        readonly HttpClient http = new();
        readonly string BaseURL;
        public API(string baseURL)
        {
            if (!baseURL.StartsWith("http://")) throw new ArgumentException("A valid URL must be passed!");
            BaseURL = baseURL;
        }
        public async Task<List<Subject>> GetSubjects()
        {
            HttpResponseMessage result = await http.GetAsync(BaseURL + "/subject");
            string body = await result.Content.ReadAsStringAsync();
            List<Subject> items = JsonSerializer.Deserialize<List<Subject>>(body) ?? [];
            return items;
        }
        public async Task<Message> DeleteSubject(int id)
        {
            string? body = null;
            try
            {
                HttpResponseMessage result = await http.DeleteAsync(BaseURL + "/subject/" + id);
                body = await result.Content.ReadAsStringAsync();
                result.EnsureSuccessStatusCode();
                return JsonSerializer.Deserialize<Message>(body)!;
            }
            catch (Exception e)
            {
                Message message = JsonSerializer.Deserialize<Message>(body ?? e.Message)!;
                message.Success = false;
                return message;
            }
        }
        public async Task<Message> AddSubject(string name)
        {
            string? body = null;
            try
            {
                HttpContent content = new StringContent(JsonSerializer.Serialize(new Subject { Name = name }), Encoding.UTF8, "application/json");
                HttpResponseMessage result = await http.PostAsync(BaseURL + "/subject", content);
                body = await result.Content.ReadAsStringAsync();
                result.EnsureSuccessStatusCode();
                return JsonSerializer.Deserialize<Message>(body)!;
            }
            catch (Exception e)
            {
                if (body == null) return new Message(e.Message, false);
                else
                {
                    Message message = JsonSerializer.Deserialize<Message>(body)!;
                    message.Success = false;
                    return message;
                }
            }
        }
        public async Task<List<User>> GetUsers()
        {
            HttpResponseMessage result = await http.GetAsync(BaseURL + "/item");
            string body = await result.Content.ReadAsStringAsync();
            List<User> items = JsonSerializer.Deserialize<List<User>>(body) ?? [];
            return items;
        }
        public async Task<Message> Login(string name, string password)
        {
            string? body = null;
            try
            {
                HttpContent content = new StringContent(JsonSerializer.Serialize(new LoginBody(name, password)), Encoding.UTF8, "application/json");
                HttpResponseMessage result = await http.PostAsync(BaseURL + "/login", content);
                body = await result.Content.ReadAsStringAsync();
                result.EnsureSuccessStatusCode();
                return JsonSerializer.Deserialize<Message>(body)!;
            }
            catch (Exception e)
            {
                if (body == null) return new Message(e.Message, false);
                else
                {
                    Message message = JsonSerializer.Deserialize<Message>(body)!;
                    message.Success = false;
                    return message;
                }
            }
        }
    }
}
