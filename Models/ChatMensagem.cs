namespace NovaAI.Models;

public enum PapelMensagem
{
    Usuario,
    Assistente
}

public class ChatMensagem(PapelMensagem papel, string conteudo)
{
    public Guid Id { get; } = Guid.NewGuid();
    public PapelMensagem Papel { get; } = papel;
    public string Conteudo { get; set; } = conteudo;
}
