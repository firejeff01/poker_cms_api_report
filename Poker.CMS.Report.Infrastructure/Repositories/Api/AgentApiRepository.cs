using Microsoft.Extensions.Options;
using Poker.CMS.Common.Api.Response.Internal;
using Poker.CMS.Report.Infrastructure.Repositories.Api.Interface;
using System.Text.Json;
using Poker.CMS.Report.Shared.Settings;

namespace Poker.CMS.Report.Infrastructure.Repositories.Api
{
    public class AgentApiRepository : IAgentApiRepository
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public AgentApiRepository(IHttpClientFactory httpClientFactory, IOptions<AppSettings> appSettings)
        {
            _httpClient = httpClientFactory.CreateClient("LogHttpClient");
            _apiUrl = appSettings.Value.Urls.Main;
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", appSettings.Value.ApiKeys.InternalApiKey);
        }

        public async Task<IEnumerable<Agent>> GetListAsync()
        {
            var apiFullUrl = $"{_apiUrl}/api/internal/agent/list";
            HttpResponseMessage response = await _httpClient.GetAsync(apiFullUrl);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<IEnumerable<Agent>>(responseBody);

                return result == null ? throw new HttpRequestException("Deserialized api content is null.") : result;
            }
            else
            {
                throw new HttpRequestException($"Error fetching user data: {response.StatusCode}");
            }
        }

        public async Task<IEnumerable<Agent>> GetListAsync(long startId, int batchSize, DateTime endTime)
        {
            return await GetListAsync();
        }

        /// <summary>
        /// 取得 migration 資料筆數
        /// </summary>
        /// <param name="startId"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> CountAsync(long startId, DateTime endTime)
        {
            var list = await GetListAsync();

            return list.Count();
        }

        /// <summary>
        /// 取得 migration 起始 id
        /// </summary>
        /// <param name="startTime"></param>
        /// <returns></returns>
        public async Task<long> GetStartIdAsync(DateTime startTime)
        {
            var list = await GetListAsync();

            return list.Min(x => x.Id);
        }
    }
}