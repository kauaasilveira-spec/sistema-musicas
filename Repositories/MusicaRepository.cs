using Microsoft.EntityFrameworkCore;
using MusicasAPI.Models;
using MusicasAPI.Dtos;
using MusicasAPI.Interfaces;

namespace MusicasAPI.Repositories
{
    public class MusicaRepository : IMusicaRepository
    {
        private readonly MusicasDbContext _context;

        public MusicaRepository(MusicasDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Musica>> ListarAsync()
        {
            return await _context.Musicas.ToListAsync();
        }

        public async Task<Musica?> BuscarPorIdAsync(Guid id)
        {
            return await _context.Musicas.FindAsync(id);
        }

        public async Task<Musica> CadastrarAsync(MusicaDto musicaDto)
        {
            var novaMusica = new Musica
            {
                IdMusica = Guid.NewGuid(),
                Nome = musicaDto.Nome,
                Artista = musicaDto.Artista
            };

            await _context.Musicas.AddAsync(novaMusica);
            await _context.SaveChangesAsync();
            return novaMusica;
        }

        public async Task<bool> AtualizarAsync(Guid id, MusicaDto musicaDto)
        {
            var musicaExistente = await _context.Musicas.FindAsync(id);
            if (musicaExistente == null) return false;

            musicaExistente.Nome = musicaDto.Nome;
            musicaExistente.Artista = musicaDto.Artista;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExcluirAsync(Guid id)
        {
            var musica = await _context.Musicas.FindAsync(id);
            if (musica == null) return false;

            _context.Musicas.Remove(musica);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}