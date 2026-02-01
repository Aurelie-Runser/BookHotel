using BookHotelAnalyses.DTOs;
using System.ServiceModel;

namespace BookHotelAnalyses.SoapContracts
{
    [ServiceContract]
    public interface IAnalysesService
    {
        [OperationContract]
        List<RevenueMonthlyDto> GetRevenueMonthly(int year, int month);
    }
}
