using BookHotelAnalyses.DTOs;
using System.ServiceModel;

namespace BookHotelAnalyses.SoapContracts
{
    [ServiceContract]
    public interface IAnalysesService
    {
        [OperationContract]
        RevenuesMonthlyDto GetRevenuesMonthly(int year);

        [OperationContract]
        RoomsBookedMonthlyDto GetRoomsBookedMonthly(int year);

        [OperationContract]
        ExtrasSelectedMonthlyDto GetExtrasSelectedMonthly(int year);
    }
}
