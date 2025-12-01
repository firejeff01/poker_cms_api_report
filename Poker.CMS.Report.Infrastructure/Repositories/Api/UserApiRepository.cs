using Microsoft.Extensions.Options;
using Poker.CMS.Common.Api.Response.Internal;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using System.Text.Json;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Api
{
    public class UserApiRepository : IUserApiRepository
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public UserApiRepository(IHttpClientFactory httpClientFactory, IOptions<AppSettings> appSettings)
        {
            _httpClient = httpClientFactory.CreateClient("LogHttpClient");
            _apiUrl = appSettings.Value.Urls.Main;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", appSettings.Value.ApiKeys.InternalApiKey);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            var apiFullUrl = $"{_apiUrl}/api/internal/user?id={id}";
            HttpResponseMessage response = await _httpClient.GetAsync(apiFullUrl);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<User>(responseBody);

                return user == null ? throw new HttpRequestException("Deserialized api content is null.") : user;
            }
            else
            {
                throw new HttpRequestException($"Error fetching user data: {response.StatusCode}");
            }
        }
    }
}