using WebApiTarefasJuridicas.Data;

namespace WebApiTarefasJuridicas.Services
{
    public class TerafasService : ITarefasService
    {


        public async Task<Tarefas> CreateAsync(Tarefas tarefas)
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

        public Task<bool> UpdateAsync(int id, Tarefas tarefas)
        {
            throw new NotImplementedException();
        }

        public Task<bool?> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
