namespace Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PropertyBuilder builder = new();            

            builder.SetAddress("25 mm st")
                    .SetPrice(355)
                    .SetFloorArea(5.2)
                    .SetPropertyType(PropertyType.House)
                    .SetTransactionType(TransactionType.Sale)
                    .SetTotalBedRooms(3)
                    .SetTotalBathRooms(2)
                    .WithGym(true)
                    .WithGarden(true)
                    .WithGarage(true)
                    .WithSwimmingPool(false)
                    .WithBalcony(true);

            Property property = builder.Build();

            Console.WriteLine(property);

            Console.ReadKey();
        }
    }
}
