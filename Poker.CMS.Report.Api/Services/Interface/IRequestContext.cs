namespace Poker.CMS.Report.Api.Services.Interface
{
    public interface IRequestContext
    {
        CancellationToken CancellationToken { get; }
    }
}
