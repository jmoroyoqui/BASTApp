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
    public class TopicService
    {
        private readonly SQLiteAsyncConnection _db;

        public TopicService(DataService databaseService)
        {
            _db = databaseService.GetConnection();
        }

        public Task<List<Topic>> GetAll() =>
            _db.Table<Topic>().ToListAsync();

        public Task<List<Topic>> GetByCategory(int categoryId) =>
            _db.Table<Topic>()
               .Where(t => t.CategoryId == categoryId)
               .ToListAsync();

        public Task<int> Add(Topic topic) =>
            _db.InsertAsync(topic);

        public Task<int> Update(Topic topic) =>
            _db.UpdateAsync(topic);

        public Task<int> Delete(Topic topic) =>
            _db.DeleteAsync(topic);
    }
}
