using Microsoft.AspNetCore.Mvc;
using teste_az.Model;
using teste_az.Repository;
using teste_az.Repository.Interfaces;

namespace teste_az.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : Controller
    {
        protected readonly IUsuario _usuarioRepositorio;
        public UsuarioController(IUsuario usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> BuscarPorID(int id)
        {
            Usuario usuarios = await _usuarioRepositorio.buscarPorId(id);
            return Ok(usuarios);
        }
        [HttpPost]

        public async Task<ActionResult<Usuario>> Cadastrar([FromBody] Usuario usuario)
        {
            Usuario usuarioModel = await _usuarioRepositorio.Adiconar(usuario);
            return Ok(usuarioModel);
        }

    }
}
