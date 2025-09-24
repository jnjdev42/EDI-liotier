namespace LogiSyncLiotierEdi.DTO.CarrefourTransport
{
    public class CarrefourCrossingPoint
    {
        // "Enl / Liv" (values: "E" or "L")
        public string EnlOuLiv { get; set; }

        // "Code Lieu" / "Nom Lieu"
        public string CodeLieu { get; set; }
        public string NomLieu { get; set; }

        // Actual timestamps (often filled on E rows)
        // "Date chargement" / "Heure chargement"
        public string DateChargement { get; set; }
        public string HeureChargement { get; set; }

        // Planned timestamps
        // "Date planifiée" / "Heure planifiée"
        public string DatePlanifiee { get; set; }
        public string HeurePlanifiee { get; set; }

        // Options/flags/charges
        // "Reprise emballage" / "SAS" / "Sec" / "Frais"
        public string RepriseEmballage { get; set; }
        public string SAS { get; set; }
        public string Sec { get; set; }
        public string Frais { get; set; }

        // Quantities + refs
        // "Total EUT"
        public string TotalEUT { get; set; }

        // "N° CDE Marc."
        public string NumeroCdeMarc { get; set; }

        // Notes
        // "Contraintes permanentes" / "Commentaires étapes"
        public string ContraintesPermanentes { get; set; }
        public string CommentairesEtapes { get; set; }
    }
}
