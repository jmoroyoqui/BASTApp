using BASTApp.Data;
using BASTApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BASTApp.Services
{
    public class CategoryService
    {
        private readonly SQLiteAsyncConnection _db;

        public CategoryService(DataService databaseService)
        {
            _db = databaseService.GetConnection();
        }

        public Task<List<Category>> GetAll() =>
            _db.Table<Category>().ToListAsync();

        public Task<int> Add(Category category) =>
            _db.InsertAsync(category);
    }
}
