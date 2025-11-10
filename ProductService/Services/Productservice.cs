using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Services
{
    public class Productservice: IProductService
    {
        private readonly ProductDbContext _productDbContext;

        public Productservice(ProductDbContext productDbContext)
        {
            _productDbContext = productDbContext;
        }

        public async Task<IEnumerable<Productinfo>> GetProductinfosAsync()
        {
            return await _productDbContext.Productinfos.ToListAsync();
        }

        public async Task<Productinfo?> GetbyId(int id)
        { 
            var result = _productDbContext.Productinfos.Where(x=> x.Id == id).FirstOrDefaultAsync();
            return await result;  
        }

        public async Task<Productinfo> CreateProduct(Productinfo model)
        {
            _productDbContext.Productinfos.Add(model);
            await _productDbContext.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateProduct(int id, Productinfo model)
        {
            var trackedEntity = _productDbContext.Productinfos.Local.FirstOrDefault(e => e.Id == id);
            if (trackedEntity != null)
            {
                _productDbContext.Entry(trackedEntity).State = EntityState.Detached;
            }

            _productDbContext.Entry(model).State = EntityState.Modified;
            await _productDbContext.SaveChangesAsync();
            return true;
        }


        public void DeleteProduct(int id)
        {
            var item = _productDbContext.Productinfos.Where(x => x.Id == id).FirstOrDefault();
            if (item != null)
            {
                _productDbContext.Remove(item);
                _productDbContext.SaveChanges();
            }

        }


    }
}
