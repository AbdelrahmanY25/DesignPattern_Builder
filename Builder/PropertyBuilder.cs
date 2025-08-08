namespace Builder
{
    public class PropertyBuilder
    {
        private string address = "";
        private TransactionType transactionType = TransactionType.Sale;
        private PropertyType propertyType = PropertyType.House;
        private decimal price = 0.0m;
        private int totalBedRooms = 0;
        private int totalBathRooms = 0;
        private double floorArea = 0.0;
        private bool hasGarden = false;
        private bool hasGarage = false;
        private bool hasSwimmingPool = false;
        private bool hasBalcony = false;
        private bool hasGym = false;

        public PropertyBuilder SetAddress(string address)
        {
            this.address = address;
            return this;
        }

        public PropertyBuilder SetTransactionType(TransactionType transactionType)
        {
            this.transactionType = transactionType;
            return this;
        }

        public PropertyBuilder SetPropertyType(PropertyType propertyType)
        {
            this.propertyType = propertyType;
            return this;
        }

        public PropertyBuilder SetPrice(decimal price)
        {
            this.price = price;
            return this;
        }

        public PropertyBuilder SetTotalBedRooms(int totalBedRooms)
        {
            this.totalBedRooms = totalBedRooms;
            return this;
        }

        public PropertyBuilder SetTotalBathRooms(int totalBathRooms)
        {
            this.totalBathRooms = totalBathRooms;
            return this;
        }

        public PropertyBuilder SetFloorArea(double floorArea)
        {
            this.floorArea = floorArea;
            return this;
        }

        public PropertyBuilder WithGym(bool hasGym)
        {
            this.hasGym = hasGym;
            return this;
        }

        public PropertyBuilder WithGarden(bool hasGarden)
        {
            this.hasGarden = hasGarden;
            return this;
        }

        public PropertyBuilder WithBalcony(bool hasBalcony)
        {
            this.hasBalcony = hasBalcony;
            return this;
        }

        public PropertyBuilder WithGarage(bool hasGarage)
        {
            this.hasGarage = hasGarage;
            return this;
        }

        public PropertyBuilder WithSwimmingPool(bool hasSwimmingPool)
        {
            this.hasSwimmingPool = hasSwimmingPool;
            return this;
        }

        public Property Build()
        {
            Property property = new(address, transactionType, propertyType, price, totalBedRooms, totalBathRooms, floorArea,
                                    hasGarden, hasGarage, hasSwimmingPool, hasBalcony, hasGym);

            return property;
        }
    }
}
