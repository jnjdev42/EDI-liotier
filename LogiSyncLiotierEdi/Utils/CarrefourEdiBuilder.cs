using LogiSyncLiotierEdi.DTO.CarrefourTransport;
using System.Text.RegularExpressions;
using System.Text;
using System.Globalization;

namespace LogiSyncLiotierEdi.Utils
{
    public static class CarrefourEdiBuilder
    {
        // -------------------------------------------------------------------------
        // Builders
        // -------------------------------------------------------------------------

        /// <summary>
        /// Build a CarrefourJourneyPart from a "Voyage" data row using its header map.
        /// </summary>
        public static CarrefourJourneyPart BuildVoyage(string[] row, Dictionary<string, int> header)
        {
            // Helper to retrieve field by normalized header name (with a list of candidates for variants).
            string Get(params string[] keys)
            {
                foreach (var k in keys)
                {
                    var key = NormalizeHeader(k);
                    if (header != null && header.TryGetValue(key, out int idx) && idx >= 0 && idx < row.Length)
                        return row[idx]?.Trim();
                }
                return null;
            }

            var dto = new CarrefourJourneyPart
            {
                Voyage = Get("Voyage"),
                DateDePlan = Get("Date de Plan"),
                DateChargement = Get("Date chargement"),
                HeureChargement = Get("Heure chargement"),
                DateEnlevement = Get("Date enlèvement", "Date enlevement"),
                HeureEnl = Get("Heure enl.", "Heure enl"),
                LieuEnlevement = Get("Lieu enlèvement", "Lieu enlevement"),
                DateDeLivraison = Get("Date de livraison"),
                HeureLiv = Get("Heure liv.", "Heure liv"),
                LieuDeLivraison = Get("Lieu de livraison"),
                Tracteur = Get("Tracteur"),
                TracteurReel = Get("Tracteur réel", "Tracteur reel"),
                Remorque = Get("Remorque"),
                RemorqueReelle = Get("Remorque Réelle", "Remorque Reelle"),
                Conducteur = Get("Conducteur"),
                ConducteurReel = Get("Conducteur réel", "Conducteur reel"),
                TotalEUT = Get("Total EUT"),
                Poids = Get("Poids"),
                TypeDeCaisse = Get("Type de caisse"),
                DistanceTotaleVoyage = Get("Distance Totale Voyage", "Distance totale voyage"),
                KmApproche = Get("KM d’approche", "KM d'approche", "Km d’approche", "Km d'approche"),
                TypeDeVoyage = Get("Type de voyage"),
                Tarif = Get("Tarif"),
                CommentaireDiffuse = Get("Commentaire diffusé", "Commentaire diffuse"),
                CommentaireEnlevement = Get("Commentaire enlèvement", "Commentaire enlevement"),
                SuiviTT = Get("Suivi T&T", "Suivi T& T", "Suivi TT", "Suivi T T")
            };

            return dto;
        }

        /// <summary>
        /// Build a CarrefourCrossingPoint from a stop row ("E" or "L") using the stop header map.
        /// </summary>
        public static CarrefourCrossingPoint BuildStop(string[] row, Dictionary<string, int> header)
        {
            string Get(params string[] keys)
            {
                foreach (var k in keys)
                {
                    var key = NormalizeHeader(k);
                    if (header != null && header.TryGetValue(key, out int idx) && idx >= 0 && idx < row.Length)
                        return row[idx]?.Trim();
                }
                return null;
            }

            var cp = new CarrefourCrossingPoint
            {
                EnlOuLiv = Get("Enl / Liv", "Enl/Liv"),
                CodeLieu = Get("Code Lieu"),
                NomLieu = Get("Nom Lieu"),
                DateChargement = Get("Date chargement"),
                HeureChargement = Get("Heure chargement"),
                DatePlanifiee = Get("Date planifiée", "Date planifiee"),
                HeurePlanifiee = Get("Heure planifiée", "Heure planifiee"),
                RepriseEmballage = Get("Reprise emballage"),
                SAS = Get("SAS"),
                Sec = Get("Sec"),
                Frais = Get("Frais"),
                TotalEUT = Get("Total EUT"),
                NumeroCdeMarc = Get("N° CDE Marc.", "N° CDE Marc", "No CDE Marc", "N CDE Marc"),
                ContraintesPermanentes = Get("Contraintes permanentes"),
                CommentairesEtapes = Get("Commentaires étapes", "Commentaires etapes")
            };

            // If the first cell is the "E" or "L" token, ensure EnlOuLiv is filled
            if (string.IsNullOrWhiteSpace(cp.EnlOuLiv) && row.Length > 0)
                cp.EnlOuLiv = row[0]?.Trim();

            return cp;
        }

        // -------------------------------------------------------------------------
        // Header helpers
        // -------------------------------------------------------------------------

        public static bool IsVoyageHeader(string normalizedFirstCell)
            => normalizedFirstCell.StartsWith("voyage");

        public static bool IsStopHeader(string normalizedFirstCell)
            => normalizedFirstCell.StartsWith("enl / liv")
            || normalizedFirstCell.StartsWith("enl/liv")
            || normalizedFirstCell.Contains("enl liv");

        public static Dictionary<string, int> BuildHeaderIndex(string[] headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < headerRow.Length; i++)
            {
                var raw = headerRow[i] ?? string.Empty;
                var key = NormalizeHeader(raw);
                if (string.IsNullOrWhiteSpace(key)) continue;
                if (!map.ContainsKey(key))
                    map.Add(key, i);
            }
            return map;
        }

        public static string NormalizeHeader(string header)
        {
            var txt = (header ?? "").Trim();
            txt = txt.Replace('\n', ' ').Replace('\r', ' ');
            txt = Regex.Replace(txt, @"\s+", " ");
            txt = RemoveDiacritics(txt).ToLowerInvariant();
            return txt;
        }

        public static string RemoveDiacritics(string s)
        {
            var norm = s.Normalize(NormalizationForm.FormD);
            var chars = norm.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark);
            return new string(chars.ToArray()).Normalize(NormalizationForm.FormC);
        }

        // ----------------- Helpers -----------------

        // Returns (plannedStartDate, plannedStartHour) and outputs planned end as out params
        public static (string date, string hour) PickPlannedOrActual(
            CarrefourCrossingPoint stop,
            bool preferPlanned,
            CultureInfo fr,
            TimeZoneInfo tzi,
            out string endDate,
            out string endHour)
        {
            // Parse planned start/end (we only have one pair of strings; treat "planned" as main window)
            var planned = ParseDateTimeFromStrings(stop.DatePlanifiee, stop.HeurePlanifiee, fr, tzi);
            var actual = ParseDateTimeFromStrings(stop.DateChargement, stop.HeureChargement, fr, tzi);

            DateTime? start = preferPlanned ? planned : actual ?? planned;
            // End: if we had separate planned end, we would parse it; here fallback to start
            endDate = start?.ToString("dd/MM/yyyy") ?? null;
            endHour = start?.ToString("HH:mm") ?? null;

            string startDate = start?.ToString("dd/MM/yyyy");
            string startHour = start?.ToString("HH:mm");
            return (startDate, startHour);
        }

        public static (string date, string hour) PickActual(
            CarrefourCrossingPoint stop,
            CultureInfo fr,
            TimeZoneInfo tzi)
        {
            var actual = ParseDateTimeFromStrings(stop.DateChargement, stop.HeureChargement, fr, tzi);
            return (actual?.ToString("dd/MM/yyyy"), actual?.ToString("HH:mm"));
        }

        public static DateTime? ParseDateTimeFromStrings(string dateStr, string hourStr, CultureInfo fr, TimeZoneInfo tzi)
        {
            // Accept common variants like "dd/MM/yyyy" and HH:mm (24h)
            if (string.IsNullOrWhiteSpace(dateStr)) return null;

            // Normalize date (sometimes can be "dd/MM/yy" or contain spaces)
            dateStr = dateStr.Trim();
            hourStr = (hourStr ?? "").Trim();

            // Build a combined string then try multiple patterns
            string combined = string.IsNullOrWhiteSpace(hourStr) ? dateStr : $"{dateStr} {hourStr}";

            string[] patterns = new[]
            {
            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy H:mm",
            "dd/MM/yyyy",
            "dd/MM/yy HH:mm",
            "dd/MM/yy"
        };

            if (DateTime.TryParseExact(combined, patterns, fr, DateTimeStyles.AssumeLocal, out var dtLocal))
            {
                // Interpret as Europe/Paris local time
                var unspecified = DateTime.SpecifyKind(dtLocal, DateTimeKind.Unspecified);
                return TimeZoneInfo.ConvertTime(unspecified, tzi);
            }

            // Fallback generic parse
            if (DateTime.TryParse(combined, fr, DateTimeStyles.AssumeLocal, out var generic))
            {
                var unspecified = DateTime.SpecifyKind(generic, DateTimeKind.Unspecified);
                return TimeZoneInfo.ConvertTime(unspecified, tzi);
            }

            return null;
        }

        public static int SafeParseInt(string s, int defaultValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            if (int.TryParse(s, NumberStyles.Integer, culture, out var v)) return v;
            // Some feeds give "12,0" -> parse as decimal then cast
            if (decimal.TryParse(s, NumberStyles.Number, culture, out var dec)) return (int)Math.Round(dec, MidpointRounding.AwayFromZero);
            return defaultValue;
        }

        public static decimal SafeParseDecimal(string s, decimal defaultValue, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            if (decimal.TryParse(s, NumberStyles.Number, culture, out var v)) return v;
            return defaultValue;
        }

        public static string FirstNonEmpty(params string[] values)
        {
            return values?.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
        }

        public static string Fallback(string value, string alt) => string.IsNullOrWhiteSpace(value) ? alt : value;

        public static string JoinNonEmpty(string sep, IEnumerable<string> parts)
        {
            var data = (parts ?? Enumerable.Empty<string>()).Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
            return data.Length == 0 ? null : string.Join(sep, data);
        }
    }
}
