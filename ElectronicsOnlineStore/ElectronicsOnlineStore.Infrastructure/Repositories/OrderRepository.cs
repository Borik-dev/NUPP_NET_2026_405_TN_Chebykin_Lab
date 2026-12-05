using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicsOnlineStore.Infrastructure.Repositories
{
    public class OrderRepository: IRepository<OrderModel>
    {
        public async Task<OrderModel> GetByIdAsync(Guid id)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var order = await context.Orders.FindAsync(id);
                if (order == null)
                {
                    throw new KeyNotFoundException($"Замовлення з таким ID {id} не знайдено.");
                }
                Console.WriteLine($"Замовлення з таким ID {id} знайдено успішно.");
                return order;
            }

        }

        public async Task<IEnumerable<OrderModel>> GetAllAsync()
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var orders = await context.Orders.ToListAsync();
                if (orders == null || !orders.Any())
                {
                    throw new KeyNotFoundException("Замовлення не знайдено.");
                }
                Console.WriteLine("Замовлення знайдено успішно. Знизу список знайдених замовлень:");
                return orders;
            }
        }

        public async Task AddAsync(OrderModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Замовлення не може мати значення null.");
                }
                context.Orders.Add(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Замовлення з таким ID {entity.Id} успішно додано.");
            }
        }

        public async Task Update(OrderModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Замовлення не може мати значення null.");
                }
                var existingOrder = await context.Orders.FindAsync(entity.Id);
                if (existingOrder == null)
                {
                    throw new KeyNotFoundException($"Замовлення з таким ID {entity.Id} не знайдено.");
                }
                context.Entry(existingOrder).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Замовлення з таким ID {entity.Id} успішно оновлено.");
            }
        }

        public async Task Delete(OrderModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Замовлення не може мати значення null.");
                }
                var existingOrder = await context.Orders.FindAsync(entity.Id);
                if (existingOrder == null)
                {
                    throw new KeyNotFoundException($"Замовлення з таким ID {entity.Id} не знайдено.");
                }
                context.Orders.Remove(existingOrder);
                await context.SaveChangesAsync();
                Console.WriteLine($"Замовлення з таким ID {entity.Id} успішно видалено.");
            }
        }
    }
}
