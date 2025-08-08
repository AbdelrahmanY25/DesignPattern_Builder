namespace Builder
{
    public class Property
    {
        public Property(string address, TransactionType transactionType, PropertyType propertyType,
                        decimal price, int totalBedrooms, int totalBathrooms, double floorArea,
                        bool hasGarden, bool hasGarage, bool hasSwimmingPool, bool hasBalcony, bool hasGym)
        {
            Address = address;
            TransactionType = transactionType;
            PropertyType = propertyType;
            Price = price;
            TotalBedrooms = totalBedrooms;
            TotalBathrooms = totalBathrooms;
            FloorArea = floorArea;
            HasGarden = hasGarden;
            HasGarage = hasGarage;
            HasSwimmingPool = hasSwimmingPool;
            HasBalcony = hasBalcony;
            HasGym = hasGym;
        }

        public string Address { get; }
        public TransactionType TransactionType { get; }
        public PropertyType PropertyType { get; }
        public decimal Price { get; }
        public int TotalBedrooms { get; }
        public int TotalBathrooms { get; }
        public double FloorArea { get; }
        public bool HasGarden { get; }
        public bool HasGarage { get; }
        public bool HasSwimmingPool { get; }
        public bool HasBalcony { get; }
        public bool HasGym { get; }

        public override string ToString()
        {
            return $"Address {Address}" +
                $" \n TransactionType {TransactionType}" +
                $" \n PropertyType {PropertyType} " +
                $" \n Price {Price:C} " +
                $" \n TotalBedrooms {TotalBedrooms}," +
                $" \n Bathrooms {TotalBathrooms}," +
                $" \n FloorArea {FloorArea} m2" +
                $" \n HasGarden {(HasGarden ? ", Y" : "N")}" +
                $" \n HasGarage {(HasGarage ? ", Y" : "N")}" +
                $" \n HasSwimmingPool {(HasSwimmingPool ? ", Y" : "N")}" +
                $" \n HasBalcony {(HasBalcony ? ", Y" : "N")}" +
                $" \n HasGym {(HasGym ? ", Y" : "N")}";
        }

    }

    public enum TransactionType
    {
        Sale,
        Rent
    }

    public enum PropertyType
    {
        House,
        Apartment,
        Commercial
    }
}
