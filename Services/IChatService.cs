using System.Runtime.CompilerServices;

namespace NovaAI.Services;

public interface IChatService
{
    IAsyncEnumerable<string> ResponderAsync(string pergunta, CancellationToken ct = default);
}

public class ChatServiceFake : IChatService
{
    public async IAsyncEnumerable<string> ResponderAsync(
        string pergunta,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var texto = $"Você disse: \"{pergunta}\". Esta é uma resposta simulada para testar o fluxo do chat, " +
                    "com o texto chegando aos poucos como em uma resposta real de IA.";

        foreach (var palavra in texto.Split(' '))
        {
            await Task.Delay(45, ct);
            yield return palavra + " ";
        }
    }
}