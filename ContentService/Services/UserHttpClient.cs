using CmsApp.Shared.DTOs.Users;

namespace CmsApp.ContentService.Services
{
    public class UserHttpClient
    {
        private readonly HttpClient _httpClient;

        public UserHttpClient(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("UserService");
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid userId)
        {
            var response = await _httpClient.GetAsync($"/api/user/{userId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UserDto>();
        }
    }
}
