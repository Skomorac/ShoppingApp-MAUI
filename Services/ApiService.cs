using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using GraphQL;
using ShoppingApp.Models;

namespace ShoppingApp.Services;

public interface IApiService
{
    Task<UserResponse?> LoginAsync(string username, string password);
    Task<List<TaskItem>> GetTasksAsync(string userId);
    Task<TaskItem?> ToggleTaskAsync(string taskId);
    Task<RegisterResult> RegisterAsync(string username, string email, string password);
}

public class ApiService : IApiService
{
    private readonly GraphQLHttpClient _client;

    public ApiService()
    {
        _client = new GraphQLHttpClient(
            // new GraphQLHttpClientOptions { EndPoint = new Uri("https://api.skomorac.dev/graphql") },
            new GraphQLHttpClientOptions { EndPoint = new Uri("http://localhost:4000/graphql") },
            new NewtonsoftJsonSerializer());
    }

    public async Task<UserResponse?> LoginAsync(string username, string password)
    {
        var request = new GraphQLRequest
        {
            Query = @"
        mutation Login($username: String!, $password: String!) {
          login(username: $username, password: $password) {
            userId
            username
          }
        }",
            Variables = new { username, password }
        };

        try
        {
            var response = await _client.SendMutationAsync<dynamic>(request);

            // Ako GraphQL vrati grešku, baciće exception ili će response.Data.login biti null
            if (response.Data?.login != null)
            {
                var loginData = response.Data.login;
                return new UserResponse
                {
                    UserId = loginData.userId,
                    Username = loginData.username
                };
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"KRITIČNA GREŠKA: {ex.Message}");
            return null;
        }
    }

    public async Task<List<TaskItem>> GetTasksAsync(string userId)
    {
        var request = new GraphQLRequest
        {
            Query = @"
        query GetTasks($userId: ID) {
          tasks(userId: $userId) {
            id
            title
            completed
            userId
            createdAt
          }
        }",
            Variables = new { userId }
        };

        try
        {
            var response = await _client.SendQueryAsync<dynamic>(request);

            // Parsiranje u Listu TaskItem-a
            if (response.Data?.tasks != null)
            {
                // Newtonsoft.Json (koji koristimo u klijentu) će automatski prepoznati strukturu
                var tasksJson = response.Data.tasks.ToString();
                return Newtonsoft.Json.JsonConvert.DeserializeObject<List<TaskItem>>(tasksJson) ?? new List<TaskItem>();
            }
        }
        catch (Exception ex)
        {
            // Debugging
            System.Diagnostics.Debug.WriteLine($"Greška pri dohvatanju taskova: {ex.Message}");
        }

        return new List<TaskItem>();
    }

    public async Task<TaskItem?> ToggleTaskAsync(string taskId)
    {
        var request = new GraphQLRequest
        {
            Query = @"
        mutation ToggleTask($id: ID!) {
          toggleTaskCompleted(id: $id) {
            id
            title
            completed
          }
        }",
            Variables = new { id = taskId }
        };

        try
        {
            var response = await _client.SendMutationAsync<dynamic>(request);
            if (response.Data?.toggleTaskCompleted != null)
            {
                var json = response.Data.toggleTaskCompleted.ToString();
                return Newtonsoft.Json.JsonConvert.DeserializeObject<TaskItem>(json);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Greška pri toggle: {ex.Message}");
        }

        return null;
    }

    public async Task<RegisterResult> RegisterAsync(string username, string email, string password)
    {
        var request = new GraphQLRequest
        {
            Query = @"
        mutation Mutation($username: String!, $email: String!, $password: String!) {
            register(username: $username, email: $email, password: $password)
        }",
            Variables = new { username, email, password }
        };

        try
        {
            var response = await _client.SendMutationAsync<dynamic>(request);
            if (response.Errors != null && response.Errors.Length > 0)
            {
                // Prva greška iz GraphQL error objekta
                return new RegisterResult
                {
                    Success = false,
                    ErrorMessage = response.Errors[0].Message
                };
            }
            return new RegisterResult
            {
                Success = response.Data?.register != null,
                ErrorMessage = response.Data?.register != null ? null : "Nepoznata greška."
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"GREŠKA PRI REGISTRACIJI: {ex.Message}");
            return new RegisterResult { Success = false, ErrorMessage = ex.Message };
        }
    }
}