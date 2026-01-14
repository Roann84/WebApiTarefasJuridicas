namespace WebApiTarefasJuridicas.Data
{
    public class Tarefas
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao {  get; set; } = string.Empty;
        public string Status {  get; set; } = string.Empty;
        public string? Responsavel {  get; set; }
        public DateTime CriadaEm {  get; set; }
        public DateTime AtualizadaEm {  get; set; }
        public DateTime? ConcluidaEm {  get; set; }
        public DateTime? DeletadaEm {  get; set; }

    }
}
