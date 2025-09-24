using LogiSyncLiotierEdi.Data;
using LogiSyncLiotierEdi.Dto.GetTransport;
using LogiSyncLiotierEdi.DTO.CreateTransport;
using LogiSyncLiotierEdi.IServices;
using LogiSyncLiotierEdi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text.Json;

namespace LogiSyncLiotierEdi.Services
{
    public class TransportService : ITransportService
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TransportService> _logger;
        private readonly LogiSyncLiotierEdiDbContext _context;

        public TransportService(HttpClient httpClient, IConfiguration configuration, ILogger<TransportService> logger, LogiSyncLiotierEdiDbContext context)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _context = context;
        }

        public async Task<bool> SendCreationTransportRequest(TransportForCreateDto transportToCreate, string url)
        {
            JsonContent content;
            HttpResponseMessage response;
            _logger.LogInformation($"Sending API request ... {url}");

            SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);


            await semaphore.WaitAsync();
            try
            {
                using (var request = CreateRequest(url))
                {
                    Transport correspondingTransport = _context.Transports.AsNoTracking().FirstOrDefault(t => t.CustomerReference == transportToCreate.CustomerReference && t.CustomerId == transportToCreate.ThirdPartyId);

                    if (correspondingTransport == null)
                    {
                        // Set the transport number
                        Config config = await _context.Configs.FindAsync(1);
                        config.EdiOrderNumberCounter++;
                        _context.Configs.Update(config);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        transportToCreate.Number = correspondingTransport.Number;
                    }

                    content = JsonContent.Create(transportToCreate);

                    Log log = new Log();
                    TransportDto transportDto;

                    request.Content = content;
                    response = await _httpClient.SendAsync(request);

                    _logger.LogInformation("API Response : " + await response.Content.ReadAsStringAsync());
                    if (!response.IsSuccessStatusCode)
                    {
                        log.Message = "ERROR - Transport - refclt : " + transportToCreate.CustomerReference + " thrown an error " + response.StatusCode + ".";
                        _context.Logs.Add(log);
                        throw new Exception(await response.Content.ReadAsStringAsync());
                    }

                    string responseContent = await response.Content.ReadAsStringAsync();
                    transportDto = JsonSerializer.Deserialize<TransportDto>(responseContent);
                    if (transportDto == null)
                    {
                        log.Message = "ERROR - Transport Deserialization - refclt : " + transportToCreate.CustomerReference + " thrown an error " + response.StatusCode + ".";
                        _context.Logs.Add(log);
                        throw new Exception(log.Message);
                    }

                    log.Message = "SUCCES - Transport - refclt : " + transportToCreate.CustomerReference + " succesfully created.";

                    Transport transport = new Transport();

                    Transport transportFromDb = _context.Transports.FirstOrDefault(t => t.ExternalTransportId == transportDto.TransportId);
                    if (transportFromDb != null)
                    {
                        transport = transportFromDb;
                        transport.Number = transportToCreate.Number;
                        _context.Transports.Update(transport);
                        log.Message = "SUCCES - Transport - " + transport.ExternalTransportId + " succesfully updated.";
                    }
                    else
                    {
                        transport = new Transport();
                        transport.ExternalTransportId = transportDto.TransportId;
                        transport.CustomerReference = transportToCreate.CustomerReference;
                        transport.Number = transportToCreate.Number;
                        transport.CustomerId = transportToCreate.ThirdPartyId;
                        _context.Transports.Add(transport);
                        log.Message = "SUCCES - Transport - " + transportDto.TransportId + " succesfully created.";
                    }

                    await _context.SaveChangesAsync();

                    log.TransportId = transport.TransportId;
                    _context.Logs.Add(log);

                    await _context.SaveChangesAsync();
                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task<bool> SendDeleteTransportRequest(string number, string url)
        {

            JsonContent content;
            HttpResponseMessage response;
            Transport transport = new Transport();
            using (var request = CreateRequest(url))
            {
                content = JsonContent.Create(number);
                request.Content = content;
                response = await _httpClient.SendAsync(request);
                Log log = new Log();
                log.TransportId = transport.TransportId;
                if (!response.IsSuccessStatusCode)
                {
                    log.Message = "ERROR - Transport - " + transport.TransportId + "thrown an error" + response.StatusCode + ".";
                    throw new Exception(await response.Content.ReadAsStringAsync());

                }
                log.Message = "SUCCES - Transport - " + transport.TransportId + "succesfully created.";
                _context.Logs.Add(log);
                return response.IsSuccessStatusCode;
            }
        }

/*        public async Task<JourneyForEDIDto> SendGetTransportForEDIRequest(int journeyId, string url)
        {
            JsonContent content;
            HttpResponseMessage response;
            using (var request = CreateRequest(url+"/"+journeyId))
            {
                request.Method = HttpMethod.Get;
                //request.Headers.Add("journeyId", journeyId.ToString());
                response = await _httpClient.SendAsync(request);
                Log log = new Log();
                if (!response.IsSuccessStatusCode)
                {
                    log.Message = "ERROR - Transport - " + journeyId + "thrown an error" + response.StatusCode + ".";
                    throw new Exception(await response.Content.ReadAsStringAsync());

                }
                log.Message = "SUCCES - Transport - " + journeyId + "succesfully created.";
                _context.Logs.Add(log);
                return response.Content.ReadFromJsonAsync<JourneyForEDIDto>().Result;
            }
        }*/



        /// <summary>
        /// Instantiates a configured HttpRequestMessage.
        /// </summary>
        /// <param name="url">The url to send the request.</param>
        /// <returns>A Task containing the created HttpRequestMessage.</returns>
        private HttpRequestMessage CreateRequest(string url)
        {
            string apiKey = _configuration.GetValue<string>("ApiKey");

            // Ajouter la clé API en tant que paramètre de requête
            var builder = new UriBuilder(url);
            var query = System.Web.HttpUtility.ParseQueryString(builder.Query);
            query["key"] = apiKey;
            builder.Query = query.ToString();

            var request = new HttpRequestMessage(HttpMethod.Post, builder.ToString());
            return request;
        }



    }
}
