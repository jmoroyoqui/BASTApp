using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BASTApp.Models;
using SQLite;

namespace BASTApp.Data
{
    public class DataService
    {

        private SQLiteAsyncConnection _database;

        public async Task Init()
        {
                       if (_database != null)
                return;
            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "BASTApp.db");
            _database = new SQLiteAsyncConnection(databasePath);

            await _database.CreateTableAsync<Category>();
            await _database.CreateTableAsync<Topic>();
        }

        public SQLiteAsyncConnection GetConnection() => _database;
    }
}
