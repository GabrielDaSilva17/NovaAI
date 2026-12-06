using Microsoft.JSInterop;
using NovaAI.Models;

namespace NovaAI.Services;

public sealed class ChatHistoryStore(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? _module;

    public async Task<IReadOnlyList<ChatConversa>> ListarAsync()
    {
        var conversas = await (await ObterModuloAsync())
            .InvokeAsync<List<ChatConversa>>("listar");

        return conversas.OrderByDescending(conversa => conversa.AtualizadaEm).ToList();
    }

    public async Task<ChatConversa?> ObterAsync(Guid id)
    {
        var conversas = await ListarAsync();
        return conversas.FirstOrDefault(conversa => conversa.Id == id);
    }

    public async Task SalvarAsync(ChatConversa conversa)
    {
        var modulo = await ObterModuloAsync();
        var conversas = (await modulo.InvokeAsync<List<ChatConversa>>("listar")).ToList();
        var indice = conversas.FindIndex(item => item.Id == conversa.Id);

        if (indice < 0)
        {
            conversas.Add(conversa);
        }
        else
        {
            conversas[indice] = conversa;
        }

        await modulo.InvokeVoidAsync("salvar", conversas);
    }

    public async Task ExcluirAsync(Guid id)
    {
        var modulo = await ObterModuloAsync();
        var conversas = await modulo.InvokeAsync<List<ChatConversa>>("listar");

        await modulo.InvokeVoidAsync(
            "salvar",
            conversas.Where(conversa => conversa.Id != id).ToList());
    }

    private async ValueTask<IJSObjectReference> ObterModuloAsync()
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>(
            "import",
            "./js/chatHistory.js");

        return _module;
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
        }
    }
}
