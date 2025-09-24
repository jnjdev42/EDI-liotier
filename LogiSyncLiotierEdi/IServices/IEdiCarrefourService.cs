namespace LogiSyncLiotierEdi.IServices
{
    public interface IEdiCarrefourService
    {
        /// <summary>
        /// Process the JSON file for LPR EDI
        /// </summary>
        /// <param name="filePath">Path of JSON file</param>
        /// <returns></returns>
        Task ProcessCSVFile(string filePath);
    }
}