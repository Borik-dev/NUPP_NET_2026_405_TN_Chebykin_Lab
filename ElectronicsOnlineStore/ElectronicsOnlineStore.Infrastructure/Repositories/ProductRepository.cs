using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicsOnlineStore.Infrastructure.Repositories
{
    public class ProductRepository: IRepository<ProductModel>
    {
        public async Task<ProductModel> GetByIdAsync(Guid id)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var product =  await context.Products.FindAsync(id);

                if (product == null)
                {
                    throw new KeyNotFoundException($"Продукту з таким ID {id} не знайдено.");
                }
                Console.WriteLine($"Продукт з таким ID {id} знайдено успішно.");
                return product;
            }

        }

        public async Task<IEnumerable<ProductModel>> GetAllAsync()
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                var products = await context.Products.ToListAsync();

                if(products == null || !products.Any())
                {
                    throw new KeyNotFoundException("Продуктів не знайдено.");
                }
                Console.WriteLine("Продукти знайдено успішно. Знизу список знайдених продуктів:");
                return products;
            }
        }

        public async Task AddAsync(ProductModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Продукт не може мати значення null.");
                }
                context.Products.Add(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Продукт з таким ID {entity.Id} успішно додано.");
            }
        }

        public async Task Update(ProductModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Продукт не може мати значення null.");
                }
                var existingProduct = await context.Products.FindAsync(entity.Id);
                if (existingProduct == null)
                {
                    throw new KeyNotFoundException($"Продукт з таким ID {entity.Id} не знайдено.");
                }
                context.Entry(existingProduct).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();
                Console.WriteLine($"Продукт з таким ID {entity.Id} успішно оновлено.");
            }
        }

        public async Task Delete(ProductModel entity)
        {
            using (var context = new ElectronicOnlineStoreContext())
            {
                if (entity == null)
                {
                    throw new ArgumentNullException(nameof(entity), "Product entity cannot be null.");
                }
                var existingProduct = await context.Products.FindAsync(entity.Id);
                if (existingProduct == null)
                {
                    throw new KeyNotFoundException($"Продукт з таким ID {entity.Id} не знайдено.");
                }
                context.Products.Remove(existingProduct);
                await context.SaveChangesAsync();
                Console.WriteLine($"Продукт з таким ID {entity.Id} успішно видалено.");
            }
        }
    }
}
