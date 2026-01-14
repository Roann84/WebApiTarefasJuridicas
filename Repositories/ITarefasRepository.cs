using WebApiTarefasJuridicas.Data;

namespace WebApiTarefasJuridicas.Repositories
{
    public interface ITarefasRepository
    {
        Task<Tarefas> CreateAsync(Tarefas tarefas);
        Task<List<Tarefas>> GetAllAsync();
        Task<Tarefas> GetByIdAsync(int id);
        Task UpdateAsync(Tarefas tarefas);
        Task DeleteAsync(Tarefas tarefas);
        
    }
}
