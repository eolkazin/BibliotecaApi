using Dto.Autor;
using Microsoft.AspNetCore.Mvc;
using Models;
using Services.Autores;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutorInterface _autorService;
        public AutorController(IAutorInterface autorInterface)
        {
            _autorService = autorInterface;
        }

        [HttpGet("ListarAutores")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ListarAutores()
        {
            var autores = await _autorService.ListarAutores();
            return Ok(autores);
        }

        [HttpGet("ObterAutorPorId/{idAutor}")]
        public async Task<ActionResult<ResponseModel<AutorModel>>> ObterAutorPorId(int idAutor)
        {
            var autor = await _autorService.ObterAutorPorId(idAutor);
            return Ok(autor);
        }


        [HttpGet("BuscarAutorPorIdLivro/{idLivro}")]
        public async Task<ActionResult<ResponseModel<AutorModel>>> BuscarAutorPorIdLivro(int idLivro)
        {
            var livro = await _autorService.BuscarAutorPorIdLivro(idLivro);
            return Ok(livro);
        }

        [HttpPost("CriarAutor")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> CriarAutor(AutorCriacaoDto autorCriacaoDto)
        {
            var resposta = await _autorService.CriarAutor(autorCriacaoDto);
            return Ok(resposta);

        }

        [HttpPut("EditarAutor")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> EditarAutor(AutorEdicaoDto autorEdicaoDto)
        {
            var autor = await _autorService.EditarAutor(autorEdicaoDto);
            return Ok(autor);
        }


        [HttpDelete("ExcluirAutor/{idAutor}")]
        public async Task<ActionResult<ResponseModel<List<AutorModel>>>> ExcluirAutor(int idAutor)
        {
            var autores = await _autorService.ExcluirAutor(idAutor);
            return Ok(autores);
        }
    }
}
