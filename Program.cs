using System;

namespace ClassesProperties
{

    public partial class Freezer
    {

        private string brand;
        private int volume;
        private double temperature;
        private bool noFrost;
        private DateTime manufactureDate;

        public static string DeviceType;
        public static int WarrantyYears;

        static Freezer()
        {
            DeviceType = "Freezer";
            WarrantyYears = 3;
        }

        public Freezer() : this("Unknown", 100, -18, false, DateTime.Now)
        {
        }

        public Freezer(string brand, int volume)
            : this(brand, volume, -18, false, DateTime.Now)
        {
        }

        public Freezer(string brand, int volume, double temperature, bool noFrost, DateTime date)
        {
            this.brand = brand;
            this.volume = volume;
            this.temperature = temperature;
            this.noFrost = noFrost;
            this.manufactureDate = date;
        }

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public int Volume
        {
            get { return volume; }
            set { volume = value; }
        }

        public double Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

        public bool NoFrost
        {
            get { return noFrost; }
            set { noFrost = value; }
        }

        public DateTime ManufactureDate
        {
            get { return manufactureDate; }
            set { manufactureDate = value; }
        }
    }

    public partial class Freezer
    {
        public override string ToString()
        {
            return
                $"Brand: {brand}\n" +
                $"Volume: {volume} L\n" +
                $"Temperature: {temperature} °C\n" +
                $"NoFrost: {noFrost}\n" +
                $"Manufacture date: {manufactureDate.ToShortDateString()}\n" +
                $"Device type: {DeviceType}\n" +
                $"Warranty: {WarrantyYears} years\n";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Freezer[] freezers = new Freezer[5];

            freezers[0] = new Freezer();
            freezers[1] = new Freezer("Samsung", 250);
            freezers[2] = new Freezer("LG", 300, -20, true, new DateTime(2022, 5, 10));
            freezers[3] = new Freezer("Bosch", 280, -19, false, new DateTime(2021, 3, 15));
            freezers[4] = new Freezer("Indesit", 220, -18, true, new DateTime(2023, 1, 5));

            for (int i = 0; i < freezers.Length; i++)
            {
                Console.WriteLine($"--- Freezer #{i + 1} ---");
                Console.WriteLine(freezers[i]);
            }
        }
    }
}