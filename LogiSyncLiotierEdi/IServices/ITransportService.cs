

using LogiSyncLiotierEdi.DTO.CreateTransport;

namespace LogiSyncLiotierEdi.IServices
{
    public interface ITransportService
    {

        Task<bool> SendCreationTransportRequest(TransportForCreateDto transportToCreate, string url);
        Task<bool> SendDeleteTransportRequest(string number, string url);
        //Task<JourneyForEDIDto> SendGetTransportForEDIRequest(int journeyId, string url);
    }
}
