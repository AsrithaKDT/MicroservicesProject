using ProductService.Models;

namespace ProductService.Services
{
    public interface IProductService
    {
       Task<IEnumerable<Productinfo>> GetProductinfosAsync();

        Task<Productinfo?> GetbyId(int id);

        Task<Productinfo> CreateProduct(Productinfo model);
        Task<bool> UpdateProduct(int id, Productinfo model);

        void DeleteProduct(int id);


    }
}
