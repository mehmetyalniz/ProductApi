using ProductApi.Models;
using ProductApi.Repositories;

namespace ProductApi.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Product>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);



        public async Task AddAsync(Product product)
        {
            await _repo.AddAsync(product);
            await _repo.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<Product?> UpdateAsync(int id, Product input)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            // Güncellenecek alanlar
            existing.Name = input.Name;
            existing.Price = input.Price;

            _repo.Update(existing);
            await _repo.SaveAsync();
            return existing;
        }


    }
}
