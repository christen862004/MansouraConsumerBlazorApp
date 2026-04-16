using MansouraConsumerBlazorApp.Models;
using System.Net.Http.Json;

namespace MansouraConsumerBlazorApp.Services
{
    public class EmployeeService : IServices<Employee>
    {
        HttpClient client;
        public EmployeeService(HttpClient _client)
        {
            client = _client;
            //client=new HttpClient();
            //client.BaseAddress = new Uri("http://localhost:24406/");
        }
        public Task Add(Employee entity)
        {
            return client.PostAsJsonAsync("api/emps", entity); 
        }

        public Task Delete(int id)
        {
            return client.DeleteAsync($"api/emps/{id}");
        }

        public Task<List<Employee>> GetAllAsync()
        {
            return client.GetFromJsonAsync<List<Employee>>("api/emps");
        }

        public Task<Employee> GetAsync(int id)
        {
            return client.GetFromJsonAsync<Employee>($"api/emps/{id}");

        }

        public Task Update(int id, Employee entity)
        {
            return client.PutAsJsonAsync($"api/emps/{id}",entity);
        }
    }
}
