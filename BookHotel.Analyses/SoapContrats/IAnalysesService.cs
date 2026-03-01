using BookHotelAnalyses.Responses;
using System.ServiceModel;

namespace BookHotelAnalyses.SoapContracts
{
    [ServiceContract]
    public interface IAnalysesService
    {
        [OperationContract]
        List<RevenuesMonthlyResponse>? GetRevenuesMonthly(int year);

        [OperationContract]
        List<RoomsBookedMonthlyResponse>? GetRoomsBookedMonthly(int year);

        [OperationContract]
        List<ExtrasSelectedMonthlyResponse>? GetExtrasSelectedMonthly(int year);

        [OperationContract]
        List<ExtrasBookedMonthlyResponse>? GetExtrasBookedMonthly(int year);

        [OperationContract]
        AllAnalysesResponse GetAllAnalyses(int year);
    }
}
