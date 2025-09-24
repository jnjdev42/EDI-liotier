namespace LogiSyncLiotierEdi.Utils
{
    public static class ConstFgKeys
    {
        public const int CrossingPointTypeLoading = 1;
        public const int CrossingPointTypeDelivery = 2;
        public const int CrossingPointTypeCrossDockingLoading = 3;
        public const int CrossingPointTypeCrossDockingDelivery = 4;
        public const int CrossingPointTypeRelayLoading = 5;
        public const int CrossingPointTypeRelayDelivery = 6;
        public const int CrossingPointTypeTrainLoading = 7;
        public const int CrossingPointTypeTrainDelivery = 8;
        public const int CrossingPointTypePlaneLoading = 9;
        public const int CrossingPointTypePlaneDelivery = 10;
        public const int CrossingPointTypeShipLoading = 11;
        public const int CrossingPointTypeShipDelivery = 12;

        // Liste des IDs contenant 'Loading'
        public static readonly List<int> LoadingTypes = new List<int>
        {
            CrossingPointTypeLoading,
            CrossingPointTypeCrossDockingLoading,
            CrossingPointTypeRelayLoading,
            CrossingPointTypeTrainLoading,
            CrossingPointTypePlaneLoading,
            CrossingPointTypeShipLoading
        };

        // Liste des IDs contenant 'Delivery'
        public static readonly List<int> DeliveryTypes = new List<int>
        {
            CrossingPointTypeDelivery,
            CrossingPointTypeCrossDockingDelivery,
            CrossingPointTypeRelayDelivery,
            CrossingPointTypeTrainDelivery,
            CrossingPointTypePlaneDelivery,
            CrossingPointTypeShipDelivery
        };
    }
}
