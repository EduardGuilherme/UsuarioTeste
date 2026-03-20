using Microsoft.EntityFrameworkCore;
using teste_az.Data;
using teste_az.Model;
using teste_az.Repository.Interfaces;

namespace teste_az.Repository
{
    public class UsuarioRepositorio : IUsuario
    {
        private readonly DbContextTeste _context;

        public UsuarioRepositorio(DbContextTeste context)
        {
            _context = context;
        }
        public async Task<Usuario?> buscarPorId(int id)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<Usuario> Adiconar(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

    }
}
