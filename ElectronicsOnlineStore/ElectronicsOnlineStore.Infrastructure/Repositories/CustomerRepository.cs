using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicsOnlineStore.Infrastructure.Repositories
{
    public class CustomerRepository: IRepository<CustomerModel>
    {
        public async Task<CustomerModel> GetByIdAsync(Guid id)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var customer = await context.Customers.FindAsync(id);

                if (customer == null)
                {
                    throw new KeyNotFoundException($"Клієнта з таким ID {id} не знайдено.");
                }
                Console.WriteLine($"Клієнта з таким ID {id} знайдено успішно.");        

                return customer;
            }

        }

        public async Task<IEnumerable<CustomerModel>> GetAllAsync()
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var customers = await context.Customers.ToListAsync();

                if (customers == null || !customers.Any())
                {
                    throw new KeyNotFoundException("Клієнтів не знайдено.");
                }
                Console.WriteLine("Клієнтів знайдено успішно. Знизу список знайдених клієнтів:");
                return customers;
            }
        }

        public async Task AddAsync(CustomerModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Клієнт не може мати значення null.");
                }
                context.Customers.Add(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Клієнта з таким ID {entity.Id} успішно додано.");
            }
        }

        public async Task Update(CustomerModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Клієнт не може мати значення null.");
                }
                var existingCustomer = await context.Customers.FindAsync(entity.Id);
                if (existingCustomer == null)
                {
                    throw new KeyNotFoundException($"Клієнта з таким ID {entity.Id} не знайдено.");
                }
                context.Entry(existingCustomer).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Клієнта з таким ID {entity.Id} успішно оновлено.");
            }
        }

        public async Task Delete(CustomerModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Клієнт не може мати значення null.");
                }
                var existingCustomer = await context.Customers.FindAsync(entity.Id);
                if (existingCustomer == null)
                {
                    throw new KeyNotFoundException($"Клієнта з таким ID {entity.Id} не знайдено.");
                }
                context.Customers.Remove(existingCustomer);
                await context.SaveChangesAsync();
                Console.WriteLine($"Клієнта з таким ID {entity.Id} успішно видалено.");
            }
        }

    }
}
