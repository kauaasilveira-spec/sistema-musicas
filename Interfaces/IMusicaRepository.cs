using MusicasAPI.Models;
using MusicasAPI.Dtos;

namespace MusicasAPI.Interfaces
{
    public interface IMusicaRepository
    {
        // 1. Listar músicas
        Task<IEnumerable<Musica>> ListarAsync();

        // 2. Buscar música por Id
        Task<Musica?> BuscarPorIdAsync(Guid id);

        // 3. Cadastrar música (recebe o DTO e pode retornar a música criada)
        Task<Musica> CadastrarAsync(MusicaDto musicaDto);

        // 4. Atualizar música
        Task<bool> AtualizarAsync(Guid id, MusicaDto musicaDto);

        // 5. Excluir música
        Task<bool> ExcluirAsync(Guid id);
    }
}