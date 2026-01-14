using WebApiTarefasJuridicas.Data;

namespace WebApiTarefasJuridicas.Services
{
    public interface ITarefasService
    {
        Task<Tarefas> CreateAsync(Tarefas tarefas);
        Task<List<Tarefas>> GetAllAsync();
        Task<Tarefas> GetByIdAsync(int id);
        Task<bool> UpdateAsync(int id ,Tarefas tarefas);
        Task<bool?> DeleteAsync(int id);
    }
}
