namespace NovaAI.Models;

public sealed class ChatConversa
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateTimeOffset CriadaEm { get; set; }
    public DateTimeOffset AtualizadaEm { get; set; }
    public List<ChatMensagem> Mensagens { get; set; } = [];
}
