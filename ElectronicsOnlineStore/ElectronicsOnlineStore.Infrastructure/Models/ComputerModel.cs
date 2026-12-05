using System;

namespace ElectronicsOnlineStore.Infrastructure
{

    public class ComputerModel : ProductModel
    {

        public string Processor { get; set; }

        public int RAM { get; set; }

        public string GraphicsCard { get; set; }


        public ComputerModel(Guid id, string name, decimal price, float weight, string processor, int ram, string graphicsCard)
            : base(id, name, price, weight)
        {
            this.Processor = processor;
            this.RAM = ram;
            this.GraphicsCard = graphicsCard;
        }
    }
}

