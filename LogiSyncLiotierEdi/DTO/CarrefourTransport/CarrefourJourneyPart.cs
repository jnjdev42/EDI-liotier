namespace LogiSyncLiotierEdi.DTO.CarrefourTransport
{
    public class CarrefourJourneyPart
    {
        // "Voyage"
        public string Voyage { get; set; }

        // "Date de Plan"
        public string DateDePlan { get; set; }

        // "Date chargement" / "Heure chargement"
        public string DateChargement { get; set; }
        public string HeureChargement { get; set; }

        // "Date enlèvement" / "Heure enl."
        public string DateEnlevement { get; set; }
        public string HeureEnl { get; set; }

        // "Lieu enlèvement"
        public string LieuEnlevement { get; set; }

        // "Date de livraison" / "Heure liv."
        public string DateDeLivraison { get; set; }
        public string HeureLiv { get; set; }

        // "Lieu de livraison"
        public string LieuDeLivraison { get; set; }

        // "Tracteur" / "Tracteur réel"
        public string Tracteur { get; set; }
        public string TracteurReel { get; set; }

        // "Remorque" / "Remorque Réelle"
        public string Remorque { get; set; }
        public string RemorqueReelle { get; set; }

        // "Conducteur" / "Conducteur réel"
        public string Conducteur { get; set; }
        public string ConducteurReel { get; set; }

        // "Total EUT" / "Poids" / "Type de caisse"
        public string TotalEUT { get; set; }
        public string Poids { get; set; }
        public string TypeDeCaisse { get; set; }

        // "Distance Totale Voyage" / "KM d’approche" (or "KM d'approche")
        public string DistanceTotaleVoyage { get; set; }
        public string KmApproche { get; set; }

        // "Type de voyage" / "Tarif"
        public string TypeDeVoyage { get; set; }
        public string Tarif { get; set; }

        // "Commentaire diffusé" / "Commentaire enlèvement"
        public string CommentaireDiffuse { get; set; }
        public string CommentaireEnlevement { get; set; }

        // "Suivi T&T"
        public string SuiviTT { get; set; }
    }
}
