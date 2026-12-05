using System;
namespace ElectronicsOnlineStore.Infrastructure
{
    public class SmartphoneModel : ProductModel
    {
        //властивості смартфона
        public string OperatingSystem { get; set; }

        public int Storage { get; set; }

        public double ScreenSize { get; set; }

        public SmartphoneModel(Guid id, string name, decimal price, float weight, string operatingSystem, int storage, double screenSize)
            : base(id, name, price, weight)
        {
            this.OperatingSystem = operatingSystem;
            this.Storage = storage;
            this.ScreenSize = screenSize;
        }
    }
}

