using AutoMapper;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.Shop.Filter;


namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class ShopAppService : IShopAppService
    {
        private readonly IReportListService<MongoDBEntity.ShopEarning, Filter> _reportService;
        private readonly IMapper _mapper;

        public ShopAppService(IReportListService<MongoDBEntity.ShopEarning, Filter> reportService, IMapper mapper)
        {
            _reportService = reportService;
            _mapper = mapper;
        }

        public async Task<TResponse> GetListAsync<TResponse, TModel>(IQueryShop query)
          where TResponse : BaseReportResponse<TModel>
        {
            var filter = _mapper.Map<Filter>(query);

            (IEnumerable<MongoDBEntity.ShopEarning> list, long totalCount) = await _reportService.GetListAsync(filter);

            var response = (TResponse)Activator.CreateInstance(typeof(TResponse))!;

            response.Data = _mapper.Map<IEnumerable<TModel>>(list);
            response.RecordsTotal = (int)totalCount;

            return response;
        }
    }
}
