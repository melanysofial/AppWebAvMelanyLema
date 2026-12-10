using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/songs")]
    public class SongsController : ApiController
    {
        private readonly SongRepository repository;

        public SongsController()
        {
            repository = new SongRepository();
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(repository.GetAll());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var song = repository.GetById(id);
            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la solicitud es obligatorio.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            song.IdSong = repository.Create(song);
            return CreatedAtRoute("DefaultApi", new { controller = "songs", id = song.IdSong }, song);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, Song song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la solicitud es obligatorio.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!repository.Update(id, song))
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            if (!repository.Delete(id))
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }
    }
}
