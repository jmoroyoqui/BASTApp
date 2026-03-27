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

            SeedData();
        }

        public SQLiteAsyncConnection GetConnection() => _database;

        private async void SeedData()
        {
            if (await _database.Table<Topic>().CountAsync() == 0)
            {
                string strTopics = "Nombre masculino,Grupo musical,algo que apeste,un presidente,algo que encuentres en la playa,un héroe o villano,algo relacionado con los autos" +
                    ",algo que encuentras en internet,algo relacionado con méxico,algo que vuele,una cantante mujer,una parte del cuerpo,un actor hombre,nombre de una canción" +
                    ",un personaje de caricaturas,algo con cable,algo muy grande,algo muy pequeño,una telenovela,una profesión,un ingrediente para preparar comida,nombre de un libro" +
                    ",algo hecho de madera,un animal acuático,algo relacionado con las computadoras,algo que encuentras en una escuela,característica de un hombre" +
                    ",nombre femenino,algo relacionado con las fiestas,una actríz mujer,algo salado,algo relacionado con el deporte,nombre de una película,un animal terrestre" +
                    ",un árbol o planta,una ciudad en el mundo,característica de una mujer,palabra que termine en vocal,palabra que termine en consonante,algo dulce" +
                    ",algo con pelo,algo que use pilas,algo que encuentras en un supermercado,un cantante hombre,un juguete,una bebida,algo que brille,algo que de miedo,una fruta" +
                    ",algo que encuentras en un cine,algo que veas a tu alrededor,algo de metal,algo relacionado con los bebés,un platillo,algo relacionado con el futbol," +
                    "un país,algo relacionado con las mascotas,marca de cualquier producto,un personaje histórico,un deportista,algo suave,algo que encuentres en una farmacia," +
                    "algo que encuentres en un baño,un programa de televisión,un vegetal,una prenda de vestir,palabra que contenga la letra l,palabra que contenga la lentra m" +
                    ",palabra que contenga la letra ñ,palabra que contenga la letra u,palabra que contenga la letra r,palabra de 4 letras,palabra de 5 letras,palabra de 6 letras," +
                    "nombre de tienda o negocio,útiles escolares u oficina,cosas que encuentras dentro de un refrigerador,cosas dentro de un bolso de mujer,excusas para no ir a trabajar" +
                    ",nombre de un color,un apellido,algo que te haga reir,un lugar para esconderse,un olor,frases de mamás,menciona un familiar,un medicamento,razones para ir a la carcel," +
                    "es guapo/a pero...,palabra sonorense,algo que te haga enojar,nombre de mascota,un apodo,un vecino";
                
                var topics = new List<Topic>();
                topics.AddRange(strTopics.Split(',').Select((name, index) => new Topic
                {
                    Id = index + 1,
                    Name = name,
                    CategoryId = 1 // Asignamos la misma categoría para todos los temas
                }));
                await _database.InsertAllAsync(topics);
            }
        }
    }
}
