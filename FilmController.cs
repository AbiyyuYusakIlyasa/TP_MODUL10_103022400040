using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022400040;


    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        // Menyimpan data film dalam list sebagai contoh
        private static List<Film> films = new List<Film>
        {
            new Film { Id = 1, Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Id = 2, Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Id = 3, Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        // GET api/Film
        [HttpGet]
        public ActionResult<IEnumerable<Film>> Get()
        {
            return Ok(films); // Mengembalikan semua film
        }

        // GET api/Film/{id}
        [HttpGet("{id}")]
        public ActionResult<Film> Get(int id)
        {
            var film = films.FirstOrDefault(f => f.Id == id);  // Menyaring berdasarkan ID
            if (film == null)
                return NotFound(); // Jika film tidak ditemukan
            return Ok(film); // Mengembalikan film yang ditemukan
        }

        // POST api/Film
        [HttpPost]
        public ActionResult Post([FromBody] Film film)
        {
            // Mengatur ID secara otomatis berdasarkan jumlah film yang ada
            film.Id = films.Count + 1;  // ID dimulai dari 1 dan di-increment setiap penambahan film
            films.Add(film); // Menambahkan film ke list
            return CreatedAtAction(nameof(Get), new { id = film.Id }, film); // Mengembalikan response dengan status 201
        }

        // DELETE api/Film/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var film = films.FirstOrDefault(f => f.Id == id); // Menyaring berdasarkan ID
            if (film == null)
                return NotFound(); // Jika film tidak ditemukan
            films.Remove(film); // Menghapus film dari list
            return NoContent(); // Mengembalikan response dengan status 204
        }
    }

