using AutoMapper;
using MongoDB.Driver;
using Poker.CMS.Report.Api.ApplicationServices.Interface;
using Poker.CMS.Report.Api.Models.Api.Request;
using Poker.CMS.Report.Api.Models.Api.Response;
using Poker.CMS.Report.Domain.Services.Report.Interface;
using MongoDBEntity = Poker.CMS.Report.Infrastructure.Entities.MongoDB;
using Filter = Poker.CMS.Report.Domain.DTOs.EvCash.Filter;

namespace Poker.CMS.Report.Api.ApplicationServices
{
    public class EvCashAppService : IEvCashAppService
    {
        private readonly IReportListService<MongoDBEntity.EvEarning, Filter> _reportService;
        private readonly IMapper _mapper;

        public EvCashAppService(IReportListService<MongoDBEntity.EvEarning, Filter> reportService, IMapper mapper)
        {
            _reportService = reportService;
            _mapper = mapper;
        }


        public async Task<TResponse> GetListAsync<TResponse, TModel>(IQueryEvCash query) where TResponse : BaseReportResponse<TModel>
        {
            var filter = _mapper.Map<Filter>(query);

            (IEnumerable<MongoDBEntity.EvEarning> list, long totalCount) = await _reportService.GetListAsync(filter);

            var response = (TResponse)Activator.CreateInstance(typeof(TResponse))!;

            response.Data = _mapper.Map<IEnumerable<TModel>>(list);
            response.RecordsTotal = (int)totalCount;

            return response;
        }
    }
}
