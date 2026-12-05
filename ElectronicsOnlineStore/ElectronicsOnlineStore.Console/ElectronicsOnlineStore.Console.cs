using ElectronicsOnlineStore.ElectronicsOnlineStore.Common;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Data.Entity;
using ElectronicsOnlineStore.Infrastructure;
using ElectronicsOnlineStore.Infrastructure.Async_CRUD_Service;
using ElectronicsOnlineStore.Infrastructure.Repositories;


namespace ElectronicsOnlineStore.ElectronicsOnlineStore.Console
{
    class ElectronicsOnlineStoreConsole
    {

        static void Main(string[] args)
        {

            System.Console.OutputEncoding = Encoding.UTF8;
            System.Console.InputEncoding = Encoding.UTF8;

            //тест конекта до дб
           /* using (var context = new ElectronicOnlineStoreContext())
            {
                context.Database.Connection.Open();
                System.Console.WriteLine("Підключення до БД встановлено успішно");
                context.Database.Connection.Close();
                // Ensure database is created
                *//*context.Database.CreateIfNotExists();*//*
            }
            System.Console.ReadKey();*/



            // CREATE CRUD SERVICES

            /*  MyProductList<Computer> computerService =
                  new MyProductList<Computer>();

              MyProductList<Smartphone> smartphoneService =
                  new MyProductList<Smartphone>();

              // CREATE - ДОДАВАННЯ КОМП'ЮТЕРІВ           
              Computer computer1 = new Computer
              {
                  Name = "Lenovo Legion",
                  Price = 50000,
                  Weight = 2.5f,
                  Processor = "Intel Core i7",
                  RAM = 32,
                  GraphicsCard = "RTX 4070"
              };

              Computer computer2 = new Computer
              {
                  Name = "ASUS ROG",
                  Price = 65000,
                  Weight = 2.3f,
                  Processor = "AMD Ryzen 7",
                  RAM = 32,
                  GraphicsCard = "RTX 4080"
              };

              computerService.Create(computer1);
              computerService.Create(computer2);

              // READ ALL - ВСІ КОМП'ЮТЕРИ
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("КОМП'ЮТЕРИ");
              System.Console.WriteLine("==================================");
              foreach (Computer computer in computerService.ReadAll())
              {
                  computer.DisplayInfo();
                  System.Console.WriteLine();
              }

              // READ - ПОШУК КОМП'ЮТЕРА
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("ПОШУК КОМП'ЮТЕРА");
              System.Console.WriteLine("==================================");
              Computer foundComputer = computerService.Read(computer1.Id);
              if (foundComputer != null)
              {
                  System.Console.WriteLine($"Знайдено: {foundComputer.Name}, {foundComputer.Price:C}");
              }

              // UPDATE
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("UPDATE");
              System.Console.WriteLine("==================================");
              computer1.Price = 45000;
              computerService.Update(computer1);
              System.Console.WriteLine($"Нова ціна {computer1.Name}: {computer1.Price:C}");

              // DELETE            
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("DELETE");
              System.Console.WriteLine("==================================");
              computerService.Remove(computer2);
              System.Console.WriteLine("Після видалення:");
              foreach (Computer computer in computerService.ReadAll())
              {
                  System.Console.WriteLine($"{computer.Name} | {computer.Price:C}");
              }

              // SMARTPHONES            
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("СМАРТФОНИ");
              System.Console.WriteLine("==================================");

              Smartphone smartphone1 = new Smartphone
              {
                  Name = "Samsung Galaxy S25",
                  Price = 35000,
                  Weight = 0.2f,
                  OperatingSystem = "Android",
                  Storage = 256,
                  ScreenSize = 6.7
              };

              Smartphone smartphone2 = new Smartphone
              {
                  Name = "iPhone 17",
                  Price = 45000,
                  Weight = 0.18f,
                  OperatingSystem = "iOS",
                  Storage = 512,
                  ScreenSize = 6.3
              };
              smartphoneService.Create(smartphone1);
              smartphoneService.Create(smartphone2);

              // READ ALL
              foreach (Smartphone smartphone in smartphoneService.ReadAll())
              {
                  smartphone.DisplayInfo();
                  System.Console.WriteLine();
              }

              // READ
              System.Console.WriteLine("Пошук смартфона:");
              Smartphone foundSmartphone = smartphoneService.Read(smartphone1.Id);
              if (foundSmartphone != null)
              {
                  System.Console.WriteLine($"Знайдено: {foundSmartphone.Name}");
              }

              // UPDATE
              smartphone1.Price = 32000;
              smartphoneService.Update(smartphone1);
              System.Console.WriteLine($"Нова ціна {smartphone1.Name}: {smartphone1.Price:C}");

              // DELETE
              smartphoneService.Remove(smartphone2);
              System.Console.WriteLine("Після видалення:");
              foreach (Smartphone smartphone in smartphoneService.ReadAll())
              {
                  System.Console.WriteLine($"{smartphone.Name} | {smartphone.Price:C}");
              }

              // EXTENSION METHOD
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("EXTENSION METHOD");
              System.Console.WriteLine("==================================");
              smartphone1.GetPriceWithDiscount(10);

              // STATIC PRODUCT MEMBER            
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("STATIC PRODUCT MEMBER");
              System.Console.WriteLine("==================================");
              System.Console.WriteLine($"Кількість створених продуктів: {Product.GetProductCount()}");

              // CUSTOMER           
              System.Console.WriteLine();
            */
            System.Console.WriteLine("==================================");
            System.Console.WriteLine("CUSTOMER");
            System.Console.WriteLine("==================================");
            Customer customer1 = new Customer
            (
                "Богдан",
                "bohdan@gmail.com"
            );
            customer1.DisplayInfo();


            Customer customer2 = new Customer
              (
                  "Дмитро",
                  "dmytro@gmail.com"
              );
            customer2.DisplayInfo();

            Customer customer3 = new Customer
              (
                  "Олег",
                  "oleg@gmail.com"
              );
            customer3.DisplayInfo();

            Customer customer4 = new Customer
              (
                  "Ігор",
                  "igor@gmail.com"
              );
            customer4.DisplayInfo();

            Customer customer5 = new Customer
              (
                  "Володимир",
                  "volodymyr@gmail.com"
              );
            customer5.DisplayInfo();

            //створення репозиторіїв і сервісів для роботи з моделями
            var customerRepository = new CustomerRepository();            
            var orderRepository = new OrderRepository();           
            var productRepository = new ProductRepository();

            var serviceCustomer = new Async_CRUD_Service<CustomerModel>(customerRepository);
            var serviceOrder = new Async_CRUD_Service<OrderModel>(orderRepository);
            var serviceProduct = new Async_CRUD_Service<ProductModel>(productRepository);



            //створення покупців і їхніх профілів
            CustomerModel customerModel1 = new CustomerModel( customer1);           
            CustomerProfileModel customerProfileModel1 = new CustomerProfileModel(customerModel1.Id, "123 Main St", "555-1234");
            customerModel1.CustomerProfile = customerProfileModel1;
            serviceCustomer.CreateAsync(customerModel1).Wait();
            serviceCustomer.SaveAsync().Wait();

            CustomerModel customerModel2 = new CustomerModel( customer2);
            CustomerProfileModel customerProfileModel2 = new CustomerProfileModel(customerModel2.Id, "456 Elm St", "555-5678");
            customerModel2.CustomerProfile = customerProfileModel2;
            serviceCustomer.CreateAsync(customerModel2).Wait();
            serviceCustomer.SaveAsync().Wait();

            CustomerModel customerModel3 = new CustomerModel( customer3);
            CustomerProfileModel customerProfileModel3 = new CustomerProfileModel(customerModel3.Id, "789 Oak St", "555-9012");
            customerModel3.CustomerProfile = customerProfileModel3;
            serviceCustomer.CreateAsync(customerModel3).Wait();
            serviceCustomer.SaveAsync().Wait();

            CustomerModel customerModel4 = new CustomerModel( customer4);
            CustomerProfileModel customerProfileModel4 = new CustomerProfileModel(customerModel4.Id, "321 Pine St", "555-3456");
            customerModel4.CustomerProfile = customerProfileModel4;
            serviceCustomer.CreateAsync(customerModel4).Wait();
            serviceCustomer.SaveAsync().Wait();

            CustomerModel customerModel5 = new CustomerModel( customer5);
            CustomerProfileModel customerProfileModel5 = new CustomerProfileModel(customerModel5.Id, "654 Cedar St", "555-7890");
            customerModel5.CustomerProfile = customerProfileModel5;
            serviceCustomer.CreateAsync(customerModel5).Wait();
            serviceCustomer.SaveAsync().Wait();

            OrderModel[] orderModels = new OrderModel[8];

            orderModels[0]= new OrderModel(
                Guid.NewGuid(),
                DateTime.Now,
                customerModel1.Id
                );
            
            orderModels[1] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(1),
                customerModel2.Id
                );
            
            orderModels[2] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(2),
                customerModel3.Id
                );
            
            orderModels[3] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(3),
                customerModel4.Id
                );

            orderModels[4] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(4),
                customerModel5.Id
                );
            orderModels[5]= new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(5),
                customerModel1.Id
                );

            orderModels[6] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(6),
                customerModel2.Id
                );

            orderModels[7] = new OrderModel(
                Guid.NewGuid(),
                DateTime.Now - TimeSpan.FromDays(7),
                customerModel3.Id
                );
            

            ProductModel[] productModels = new ProductModel[10];

            productModels[0] = new ComputerModel(
                Guid.NewGuid(),
                "Lenovo Legion",
                50000,
                2.5f,
                "Intel Core i7",
                32,
                "RTX 4070"
            );

            productModels[1] = new ComputerModel(
                Guid.NewGuid(),
                "ASUS ROG",
                60000,
                2.8f,
                "Intel Core i9",
                64,
                "RTX 4080"
            );
            productModels[2]= new SmartphoneModel(
                    Guid.NewGuid(),
                    "Samsung Galaxy S25",
                    35000,
                    0.2f,
                    "Android",
                    256,
                    6.7
                );
            productModels[3] = new SmartphoneModel(
                    Guid.NewGuid(),
                    "iPhone 17",
                    45000,
                    0.18f,
                    "iOS",
                    512,
                    6.3
                );
            productModels[4]= new ComputerModel(
                    Guid.NewGuid(),
                    "HP Omen",
                    55000,
                    2.6f,
                    "AMD Ryzen 7",
                    32,
                    "RTX 4070"
                );
            productModels[5] = new ComputerModel(
                    Guid.NewGuid(),
                    "Dell XPS",
                    70000,
                    2.4f,
                    "Intel Core i7",
                    64,
                    "RTX 4080"
                );
            productModels[6] = new SmartphoneModel(
                    Guid.NewGuid(),
                    "Google Pixel 8",
                    40000,
                    0.19f,
                    "Android",
                    256,
                    6.5
                );
            productModels[7] = new SmartphoneModel(
                    Guid.NewGuid(),
                    "OnePlus 12",
                    38000,
                    0.2f,
                    "Android",
                    512,
                    6.6
                );
            productModels[8] = new ComputerModel(
                    Guid.NewGuid(),
                    "MSI Stealth",
                    65000,
                    2.7f,
                    "Intel Core i9",
                    64,
                    "RTX 4090"
                );
            productModels[9] = new SmartphoneModel(
                    Guid.NewGuid(),
                    "Xiaomi Mi 13",
                    30000,
                    0.18f,
                    "Android",
                    256,
                    6.4
                );
            
            foreach (var productModel in productModels)
            {
                serviceProduct.CreateAsync(productModel).Wait();
            }
            serviceProduct.SaveAsync().Wait();




            OrderItemModel[] orderItemModels = new OrderItemModel[10];

            orderItemModels[0] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[0].Id,
                productModels[0].Id,
                1,
                productModels[0].Price
            );


            orderItemModels[1] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[1].Id,
                productModels[1].Id,
                1,
                productModels[1].Price
            );

            orderItemModels[2] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[2].Id,
                productModels[2].Id,
                1,
                productModels[2].Price
            );

            orderItemModels[3] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[3].Id,
                productModels[3].Id,
                1,
                productModels[3].Price
            );

            orderItemModels[4] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[4].Id,
                productModels[4].Id,
                1,
                productModels[4].Price
            );

            orderItemModels[5] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[5].Id,
                productModels[5].Id,
                1,
                productModels[5].Price
            );

            orderItemModels[6] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[6].Id,
                productModels[6].Id,
                1,
                productModels[6].Price
            );

            orderItemModels[7] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[7].Id,
                productModels[7].Id,
                1,
                productModels[7].Price
            );

            orderItemModels[8] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[0].Id,
                productModels[8].Id,
                1,
                productModels[8].Price
            );

            orderItemModels[9] = new OrderItemModel(
                Guid.NewGuid(),
                orderModels[1].Id,
                productModels[9].Id,
                1,
                productModels[9].Price
            );

            foreach (var  order in orderModels)
            {
               foreach (var orderItem in orderItemModels.Where(oi => oi.OrderId == order.Id))
                {
                    order.Items.Add(orderItem);
                }
                serviceOrder.CreateAsync(order).Wait();
                serviceOrder.SaveAsync().Wait();

            }







            /*
              // PURCHASE + EVENT           
              System.Console.WriteLine();
              System.Console.WriteLine("==================================");
              System.Console.WriteLine("ПОКУПКА ПРОДУКТУ");
              System.Console.WriteLine("==================================");
              customer.BuyProduct(computer1);
              System.Console.WriteLine();

            */

            /* MyProductListAsync <Product> listCompsProducts = new MyProductListAsync<Product>();
             MyProductListAsync<Product> listSmarthaPhonesProducts = new MyProductListAsync<Product>();


             Parallel.For(0, 5, i =>
               {
                   Smartphone randomSmartphone = Smartphone.CreateRandomSmartphone();
                   listSmarthaPhonesProducts.CreateAsync(randomSmartphone);
               });

               Parallel.For(0, 5, i =>
               {
                   Computer randomComputer = Computer.CreateRandomComputer();
                   listCompsProducts.CreateAsync(randomComputer);
               });*/




            /*
              listProducts.SaveAsync().Wait();
            
            
              var minPrice = listProducts.Min(p => p.Price);
              System.Console.WriteLine("Мінімальна ціна товару: " + minPrice);
              var maxPrice = listProducts.Max(p => p.Price);
              System.Console.WriteLine("Максимальна ціна товару: " + maxPrice);
              var avgPrice = listProducts.Average(p => p.Price);
              System.Console.WriteLine("Середня ціна товару: " + avgPrice);
              var minWeight = listProducts.Min(p => p.Weight);
              System.Console.WriteLine("Мінімальна вага товару: " + minWeight);
              var maxWeight = listProducts.Max(p => p.Weight);
              System.Console.WriteLine("Максимальна вага товару: " + maxWeight);
              var avgWeight = listProducts.Average(p => p.Weight);
              System.Console.WriteLine("Середня вага товару: " + avgWeight);
              listProducts.ReadAllAsync().Wait();
              listProducts.RemoveAsync(listProducts.Skip(30).FirstOrDefault()).Wait();
              listProducts.UpdateAsync(listProducts.Skip(50).FirstOrDefault()).Wait();*/

        }
    }
}