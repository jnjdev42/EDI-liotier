
using ClosedXML.Excel;
using LogiSyncLiotierEdi.DTO.CarrefourTransport;
using LogiSyncLiotierEdi.DTO.CreateTransport;
using LogiSyncLiotierEdi.IServices;
using LogiSyncLiotierEdi.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LogiSyncLiotierEdi.Services
{
    public class EdiCarrefourService : IEdiCarrefourService
    {
        private readonly ILogger<EdiCarrefourService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        System.Globalization.CultureInfo culture;
        public EdiCarrefourService(ILogger<EdiCarrefourService> logger, IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _configuration = configuration;
            _serviceScopeFactory = serviceScopeFactory;

            culture = new System.Globalization.CultureInfo("fr-FR");
        }

        public async Task ProcessCSVFile(string filePath)
        {
            bool processOk = true;

            // --- Basic validations
            if (string.IsNullOrWhiteSpace(filePath))
            {
                _logger.LogError("ProcessExcelFile: filePath is null or empty.");
                return;
            }
            if (!File.Exists(filePath))
            {
                _logger.LogError("ProcessExcelFile: file not found: {Path}", filePath);
                return;
            }

            // Optional: small delay if you expect another process to finish writing the file
            await Task.Delay(5000);
            _logger.LogInformation("Processing Excel file: {Path}", filePath);

            // --- Parsing state (no nested functions)
            CarrefourTransport current = null;                      // currently built transport
            Dictionary<string, int> currentHeaderMap = null;        // header map for Voyage section
            Dictionary<string, int> stopHeaderMap = null;           // header map for Enl/Liv section
            bool expectingVoyageData = false;                       // next row after Voyage header is data
            bool inStopSection = false;                             // we are inside stops section

            try
            {
                using (var workbook = new XLWorkbook(filePath))
                {
                    // Pick the first non-empty worksheet
                    var ws = workbook.Worksheets.Worksheet(1);
                    if (ws == null)
                    {
                        _logger.LogError("No worksheet found in Excel file.");
                        return;
                    }

                    // Iterate rows in the used range
                    var used = ws.RangeUsed();
                    if (used == null)
                    {
                        _logger.LogWarning("Worksheet has no used range.");
                    }
                    else
                    {
                        foreach (var row in used.Rows())
                        {
                            // Extract all cell values in the row as strings
                            var cells = new List<string>();
                            foreach (var cell in row.Cells())
                            {
                                // NOTE: GetString() is safe: returns formatted string
                                cells.Add(cell.GetString()?.Trim() ?? string.Empty);
                            }

                            // Skip empty rows
                            bool allEmpty = true;
                            for (int k = 0; k < cells.Count; k++)
                            {
                                if (!string.IsNullOrWhiteSpace(cells[k])) { allEmpty = false; break; }
                            }
                            if (allEmpty) continue;

                            // First cell logic (what you were logging as "nomFirst")
                            string firstCell = cells.Count > 0 ? cells[0] : string.Empty;
                            string normFirst = CarrefourEdiBuilder.NormalizeHeader(firstCell);

                            // --- Detect "Voyage" header row
                            if (CarrefourEdiBuilder.IsVoyageHeader(normFirst))
                            {
                                // If we already have a transport being built, flush it before starting a new one
                                if (current != null)
                                {
                                    bool ok = await FlushTransportAsync(current, "new voyage header");
                                    processOk &= ok;

                                    // Reset state for next transport
                                    current = null;
                                    currentHeaderMap = null;
                                    stopHeaderMap = null;
                                    expectingVoyageData = false;
                                    inStopSection = false;
                                }

                                currentHeaderMap = CarrefourEdiBuilder.BuildHeaderIndex(cells.ToArray());
                                expectingVoyageData = true;
                                inStopSection = false;

                                _logger.LogInformation("Detected Voyage header.");
                                continue;
                            }

                            // --- Handle the "Voyage" data row just after the header
                            if (expectingVoyageData)
                            {
                                var voyage = CarrefourEdiBuilder.BuildVoyage(cells.ToArray(), currentHeaderMap);

                                current = new CarrefourTransport
                                {
                                    Voyage = voyage,
                                    Stops = new List<CarrefourCrossingPoint>()
                                };

                                expectingVoyageData = false;
                                inStopSection = false;

                                _logger.LogInformation("Voyage created: {Voyage} - {From} -> {To}",
                                    voyage?.Voyage, voyage?.LieuEnlevement, voyage?.LieuDeLivraison);
                                continue;
                            }

                            // --- Detect "Enl / Liv" header row (start of stops section)
                            if (CarrefourEdiBuilder.IsStopHeader(normFirst))
                            {
                                stopHeaderMap = CarrefourEdiBuilder.BuildHeaderIndex(cells.ToArray());
                                inStopSection = true;
                                _logger.LogInformation("Detected 'Enl / Liv' header.");
                                continue;
                            }

                            // --- Parse stop rows (only rows that start with 'E' or 'L')
                            if (inStopSection && current != null)
                            {
                                if (string.Equals(firstCell, "E", StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(firstCell, "L", StringComparison.OrdinalIgnoreCase))
                                {
                                    var cp = CarrefourEdiBuilder.BuildStop(cells.ToArray(), stopHeaderMap);
                                    current.Stops.Add(cp);
                                    _logger.LogInformation("Stop added ({EorL}) {CodeLieu} - {NomLieu}",
                                        cp.EnlOuLiv, cp.CodeLieu, cp.NomLieu);
                                    continue;
                                }

                                // If inside stop section but row is neither E/L nor a new header, ignore.
                                continue;
                            }

                            // Any other row types are ignored.
                        }
                    }
                }

                // --- End of file: flush the last transport if any
                if (current != null)
                {
                    bool ok = await FlushTransportAsync(current, "end of file");
                    processOk &= ok;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while reading the Excel file.");
                processOk = false;
            }

            if (processOk)
            {
                MoveFileToOldFolder(filePath);
            }
        }

        // Keep your non-nested helper here (same as before). No nested/local functions.
        private async Task<bool> FlushTransportAsync(CarrefourTransport current, string reason)
        {
            try
            {
                _logger.LogInformation("Flushing current transport ({Reason}): Voyage={Voyage}, Stops={Count}",
                    reason, current?.Voyage?.Voyage, current?.Stops?.Count ?? 0);

                bool ok = await CreateTransport(current);

                if (ok)
                    _logger.LogInformation("Transport created successfully.");
                else
                    _logger.LogWarning("Transport creation returned false.");

                return ok;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating transport.");
                return false;
            }
        }
        private async Task<bool> CreateTransport(CarrefourTransport transportOrder)
        {
            // Use fr-FR to parse typical dd/MM/yyyy and numeric with comma
            CultureInfo fr = CultureInfo.GetCultureInfo("fr-FR");

            // Time zone for Europe/Paris
            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Paris");

            bool valid = true;

            if (transportOrder == null)
            {
                _logger.LogWarning("Received null CarrefourTransport.");
                return false;
            }

            var voyage = transportOrder.Voyage ?? new CarrefourJourneyPart();
            var stops = (transportOrder.Stops ?? new List<CarrefourCrossingPoint>()).ToList();

            _logger.LogInformation($"Traitement du JSON Carrefour - NB STOPS: {stops.Count}");

            // Pick first loading (E) and first delivery (L)
            var loadingStop = stops.FirstOrDefault(s => string.Equals(s.EnlOuLiv, "E", StringComparison.OrdinalIgnoreCase));
            var deliveryStop = stops.FirstOrDefault(s => string.Equals(s.EnlOuLiv, "L", StringComparison.OrdinalIgnoreCase));

            if (loadingStop == null || deliveryStop == null)
            {
                // If one of them is missing, we still try to build what we can but we log a warning
                _logger.LogWarning("Missing loading (E) or delivery (L) stop. E found? {E}, L found? {L}",
                    loadingStop != null, deliveryStop != null);
            }

            // Compute commons from Voyage
            int paletQty = CarrefourEdiBuilder.SafeParseInt(voyage.TotalEUT, defaultValue: 0, fr);
            decimal weightKg = CarrefourEdiBuilder.SafeParseDecimal(voyage.Poids, defaultValue: 0m, fr);
            decimal loadLength = CarrefourEdiBuilder.SafeParseDecimal(voyage.TypeDeCaisse, defaultValue: 13.40m, fr); // Fallback to standard trailer length
            int km = CarrefourEdiBuilder.SafeParseInt(voyage.DistanceTotaleVoyage, defaultValue: 0, fr);

            // Build crossing points list
            var crossingPoints = new List<CrossingPointForCreateDto>();

            // Map LOADING crossing point (CrossingPointTypeId = 1)
            if (loadingStop != null)
            {
                var (startDate, startHour) = CarrefourEdiBuilder.PickPlannedOrActual(loadingStop, preferPlanned: true, fr, tzi, out var endDate, out var endHour);
                var (realDate, realHour) = CarrefourEdiBuilder.PickActual(loadingStop, fr, tzi);

                crossingPoints.Add(new CrossingPointForCreateDto
                {
                    Position = 0,
                    CrossingPointTypeId = 1, // 1 = Loading
                                             // Dates & times
                    StartDate = startDate,
                    StartHour = startHour,
                    EndDate = endDate,
                    EndHour = endHour,
                    ScheduleDate = startDate,
                    ScheduleHour = startHour,
                    RealDate = realDate,
                    RealHour = realHour,
                    // Quantities
                    PaletQuantity = paletQty == 0 ? CarrefourEdiBuilder.SafeParseInt(loadingStop.TotalEUT, 0, fr) : paletQty,
                    Weight = weightKg > 0 ? weightKg : null,
                    LoadLength = loadLength,
                    Volume = null,
                    // Addressing (Carrefour model lacks precise fields: leave blanks)
                    Name = CarrefourEdiBuilder.Fallback(loadingStop.NomLieu, "Loading"),
                    AddressName = CarrefourEdiBuilder.Fallback(loadingStop.NomLieu, "Loading"),
                    Address1 = "",     // TODO: resolve from CodeLieu if you have an internal directory
                    Address2 = "",
                    CityName = "",     // TODO
                    PostalCode = "",   // TODO
                    CountryId = 79,    // FR (kept as in your previous code; adjust if needed)
                    SaveAddress = false,
                    IsAddressApproximativelyLocated = true,
                    Latitude = null,   // TODO: geocode from CodeLieu if available
                    Longitude = null,  // TODO
                                       // Notes / refs
                    Memo = CarrefourEdiBuilder.JoinNonEmpty(" - ", new[]
                    {
                    voyage.CommentaireEnlevement,
                    loadingStop.ContraintesPermanentes,
                    loadingStop.CommentairesEtapes
                }),
                    Reference = loadingStop.NumeroCdeMarc
                });
            }

            // Map DELIVERY crossing point (CrossingPointTypeId = 2)
            if (deliveryStop != null)
            {
                var (startDate, startHour) = CarrefourEdiBuilder.PickPlannedOrActual(deliveryStop, preferPlanned: true, fr, tzi, out var endDate, out var endHour);
                var (realDate, realHour) = CarrefourEdiBuilder.PickActual(deliveryStop, fr, tzi);

                crossingPoints.Add(new CrossingPointForCreateDto
                {
                    Position = 1,
                    CrossingPointTypeId = 2, // 2 = Delivery
                                             // Dates & times
                    StartDate = startDate,
                    StartHour = startHour,
                    EndDate = endDate,
                    EndHour = endHour,
                    // In your old code, Schedule for delivery was the end
                    ScheduleDate = endDate ?? startDate,
                    ScheduleHour = endHour ?? startHour,
                    RealDate = realDate,
                    RealHour = realHour,
                    // Quantities
                    PaletQuantity = paletQty == 0 ? CarrefourEdiBuilder.SafeParseInt(deliveryStop.TotalEUT, 0, fr) : paletQty,
                    Weight = weightKg > 0 ? weightKg : null,
                    LoadLength = loadLength,
                    Volume = null,
                    // Addressing (same caveats as above)
                    Name = CarrefourEdiBuilder.Fallback(deliveryStop.NomLieu, "Delivery"),
                    AddressName = CarrefourEdiBuilder.Fallback(deliveryStop.NomLieu, "Delivery"),
                    Address1 = "",     // TODO
                    Address2 = "",
                    CityName = "",     // TODO
                    PostalCode = "",   // TODO
                    CountryId = 79,    // FR
                    SaveAddress = false,
                    IsAddressApproximativelyLocated = true,
                    Latitude = null,   // TODO
                    Longitude = null,  // TODO
                                       // Notes / refs
                    Memo = CarrefourEdiBuilder.JoinNonEmpty(" - ", new[]
                    {
                    voyage.CommentaireDiffuse,
                    deliveryStop.ContraintesPermanentes,
                    deliveryStop.CommentairesEtapes
                }),
                    Reference = deliveryStop.NumeroCdeMarc
                });
            }

            // Build JourneyPart
            var journeyPart = new JourneyPartForCreateDto
            {
                CrossingPoints = crossingPoints,
                Charterings = new List<object>(),
                Km = km > 0 ? km : 1,
                BaseDuration = 0,
                HereMapRequestResult = "",
                CostPrice = null
            };

            // Compute top-level dates for transport
            // FirstLoadingDate from loading start, LastDeliveryDate from delivery end
            string firstLoadingDate = crossingPoints
                .Where(cp => cp.CrossingPointTypeId == 1)
                .Select(cp => cp.StartDate)
                .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));

            string lastDeliveryDate = crossingPoints
                .Where(cp => cp.CrossingPointTypeId == 2)
                .Select(cp => string.IsNullOrWhiteSpace(cp.EndDate) ? cp.StartDate : cp.EndDate)
                .LastOrDefault(s => !string.IsNullOrWhiteSpace(s));

            // Build FreightExchange location snapshot (kept minimal because we lack addresses)
            var freightExchangeLocations = new List<FreightExchangeLocationForCreateDto>
        {
            new FreightExchangeLocationForCreateDto
            {
                LoadingCityName = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 1)?.CityName ?? "",
                LoadingCountryId = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 1)?.CountryId ?? 79,
                LoadingPostalCode = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 1)?.PostalCode ?? "",
                DeliveryCityName = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 2)?.CityName ?? "",
                DeliveryCountryId = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 2)?.CountryId ?? 79,
                DeliveryPostalCode = crossingPoints.FirstOrDefault(cp => cp.CrossingPointTypeId == 2)?.PostalCode ?? ""
            }
        };

            // Billing lines (kept your old defaults; adjust to your EDI company config)
            var billingLines = new List<TransportBillingLineForCreateDto>
        {
            new TransportBillingLineForCreateDto
            {
                IsMain = true,
                Quantity = 1m,
                SalesVATCodeId = 19,
                CurrencyId = 1,
                ItemId = 117,
                SalesUnitId = 3,
                UnitPrice = 0m // NOTE: you previously didn't set UnitPrice; set to 0 by default
            }
        };

            // Truck types (kept your old default 1)
            var truckTypes = new List<TransportFreightExchangeTruckTypeForCreateDto>
        {
            new TransportFreightExchangeTruckTypeForCreateDto { FreightExchangeTruckTypeId = 1 }
        };

            // Compose reference/number
            string customerRef = CarrefourEdiBuilder.FirstNonEmpty(
                deliveryStop?.NumeroCdeMarc,
                loadingStop?.NumeroCdeMarc,
                voyage?.Voyage
            );

            string number = (customerRef ?? "CARREFOUR") + _configuration.GetValue<string>("EDI:LPR:TransportPrefix");

            // Build Transport DTO
            var transport = new TransportForCreateDto
            {
                // Identifications and toggles
                Label = voyage?.Voyage,
                Locked = false,
                IsPlanned = true,
                Internal = false,
                IsDirectInvoice = false,
                IsFullLoad = true,
                CreditNote = false,
                HazardGoods = false,
                Spot = false,
                SentToB2PWeb = false,
                SentToTimocom = false,
                SentToTeleroute = false,

                // Admin / ownership
                AgencyId = 4, // TODO: move to config per EDI company if needed
                ThirdPartyId = _configuration.GetValue<int>("EDI:Carrefour:ThirdpartyId"),
                GoodTypeId = 2, // kept from previous code

                // Metrics
                Weight = weightKg,
                LoadLength = loadLength,
                Km = journeyPart.Km,
                Co2 = 0, // TODO: compute CO2 if/when available

                // Quantities
                ItemQuantity = 1,
                PaletNumber = paletQty > 0 ? paletQty : (int?)null,

                // Dates
                EntryDateTime = DateTime.UtcNow.ToString("dd/MM/yyyy", fr),
                FirstLoadingDate = firstLoadingDate,
                LastDeliveryDate = lastDeliveryDate,

                // Parties/contact (Carrefour model does not provide phones -> left blank)
                CustomerPhone = "",
                SupplierPhone = "",
                CustomerContactName = "",
                SupplierContactName = "",

                // Memos
                InternalMemo = CarrefourEdiBuilder.FirstNonEmpty(voyage?.CommentaireDiffuse, voyage?.CommentaireEnlevement),
                DriverMemo = "",
                CustomerMemo = "",

                // Referencing
                CustomerReference = customerRef,
                Number = number,

                // Collections
                TransportFreightExchangeTruckTypes = truckTypes,
                TransportBillingLines = billingLines,
                JourneyParts = new List<JourneyPartForCreateDto> { journeyPart },
                FreightExchangeLocations = freightExchangeLocations,
                Tags = new List<object>(),

                // Not provided here
                CharteringUserId = null,
                DriverId = null,
                ContactId = null,
                UniqueInvoice = false,
                MinTemperature = null,
                MaxTemperature = null,
                FreightExchangeOfferPrice = null,
                Litigation = false,
                LinkedTransportId = null
            };

            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var transportService = scope.ServiceProvider.GetRequiredService<ITransportService>();
                var endpoint = _configuration.GetValue<string>("Server") + "/api/external/create-transport";
                valid = valid && await transportService.SendCreationTransportRequest(transport, endpoint);
            }

            return valid;
        }

        // Function to delete a file
        private void MoveFileToOldFolder(string filePath)
        {
            try
            {
                // Check if the file exists
                if (File.Exists(filePath))
                {
                    // Get the directory of the file
                    string directory = Path.GetDirectoryName(filePath);

                    // Create the destination path (./old/filename)
                    string destinationDirectory = Path.Combine(directory, "old");

                    // Ensure the destination directory exists
                    if (!Directory.Exists(destinationDirectory))
                    {
                        Directory.CreateDirectory(destinationDirectory);
                    }

                    // Get the file name
                    string fileName = Path.GetFileName(filePath);

                    // Construct the full destination path
                    string destinationPath = Path.Combine(destinationDirectory, fileName);

                    // Move the file
                    File.Move(filePath, destinationPath);

                    Console.WriteLine("File moved successfully to: " + destinationPath);
                }
                else
                {
                    Console.WriteLine("File not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        static DateTime ParseDateTime(string dateString, string[] formats)
        {
            string correctedDateString = dateString.Replace('�', 'à');
            DateTime parsedDate;
            bool success = DateTime.TryParseExact(
                correctedDateString,
                formats,
                new CultureInfo("fr-FR"),
                DateTimeStyles.None,
                out parsedDate
            );

            return success ? parsedDate : DateTime.MinValue;
        }
    }
}
