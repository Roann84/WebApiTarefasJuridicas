using WebApiTarefasJuridicas.Data;

namespace WebApiTarefasJuridicas.Repositories
{
    public class TarefasRepository : ITarefasRepository
    {

        public Task<Tarefas> CreateAsync(Tarefas tarefas)
        {
            throw new NotImplementedException();
        }

        public Task<List<Tarefas>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Tarefas> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Tarefas tarefas)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(Tarefas tarefas)
        {
            throw new NotImplementedException();
        }
    }
}
