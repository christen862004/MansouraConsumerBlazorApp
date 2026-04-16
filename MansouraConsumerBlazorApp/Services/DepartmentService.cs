using MansouraConsumerBlazorApp.Models;
using System.Net.Http.Json;

namespace MansouraConsumerBlazorApp.Services
{
    public class DepartmentService : IServices<Department>
    {
        HttpClient _httpClient;
        public DepartmentService(HttpClient client)//but ask (inject)
        {
            _httpClient = client;
            //_httpClient = new HttpClient();
            //_httpClient.BaseAddress =new Uri("http://localhost:24406/");
        }
        public Task Add(Department entity)
        {
            throw new NotImplementedException();
        }

        public Task Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Department>> GetAllAsync()
        {
            return _httpClient.GetFromJsonAsync<List<Department>>("api/Department");
        }

        public Task<Department> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task Update(int id, Department entity)
        {
            throw new NotImplementedException();
        }
    }
}
