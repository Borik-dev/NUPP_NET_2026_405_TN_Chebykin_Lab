using ElectronicsOnlineStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicsOnlineStore.Infrastructure.Async_CRUD_Service
{
    public class Async_CRUD_Service<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly IRepository<T> _repository;

        public Async_CRUD_Service(IRepository<T> repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateAsync(T element)
        {
            
            try
            {
                await _repository.AddAsync(element);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<T> ReadAsync(Guid id)
        {
            try
            {
                return await _repository.GetByIdAsync(id);
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            try
            {
                return await _repository.GetAllAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            try
            {
                var allItems = await _repository.GetAllAsync();
                return allItems.Skip((page - 1) * amount).Take(amount);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> UpdateAsync(T element)
        {
            try
            {
                await _repository.Update(element);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveAsync(T element)
        {
            try
            {
                await _repository.Delete(element);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SaveAsync()
        {
            Console.WriteLine("Зміни збережено");
            return true;
        }
    }
}
