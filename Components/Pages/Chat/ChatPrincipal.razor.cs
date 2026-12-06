using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using NovaAI.Models;
using NovaAI.Services;

namespace NovaAI.Components.Pages.Chat;

public partial class ChatPrincipal : IAsyncDisposable
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    [Inject] private IChatService Servico { get; set; } = default!;
    [Inject] private ChatHistoryStore Historico { get; set; } = default!;
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    [Parameter] public Guid? ConversationId { get; set; }
    [Parameter] public Guid? NewChatId { get; set; }

    private readonly List<ChatMensagem> _mensagens = [];

    private readonly string[] _sugestoes =
    [
        "Resumir um texto",
        "Explicar um conceito",
        "Ajudar com código",
        "Planejar meu dia"
    ];

    private ElementReference _areaMensagens;
    private ElementReference _campoTexto;
    private IJSObjectReference? _modulo;
    private DotNetObjectReference<ChatPrincipal>? _referencia;
    private CancellationTokenSource? _cts;
    private Guid? _conversationId;
    private string? _loadedRouteKey;
    private ChatConversa? _currentConversation;
    private bool _conversationLoaded;

    private string _texto = string.Empty;
    private bool _respondendo;
    private bool _rolarParaFim;
    private bool _resetarAltura;
    private bool _menuAberto;

    private bool PodeEnviar => !_respondendo && !string.IsNullOrWhiteSpace(_texto);

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _modulo = await JS.InvokeAsync<IJSObjectReference>(
                "import", "./Components/Pages/Chat/ChatPrincipal.razor.js");

            _referencia = DotNetObjectReference.Create(this);
            await _modulo.InvokeVoidAsync("inicializar", _campoTexto, _referencia);
        }

        if (_modulo is null) return;

        var routeKey = ConversationId is Guid conversationId
            ? $"conversation:{conversationId}"
            : NewChatId is Guid newChatId
                ? $"new:{newChatId}"
                : "root";

        if (!_conversationLoaded || _loadedRouteKey != routeKey)
        {
            _conversationLoaded = true;
            _loadedRouteKey = routeKey;
            await LoadConversationAsync(ConversationId);
            StateHasChanged();
        }

        if (_resetarAltura)
        {
            _resetarAltura = false;
            await _modulo.InvokeVoidAsync("ajustarAltura", _campoTexto);
        }

        if (_rolarParaFim)
        {
            _rolarParaFim = false;
            await _modulo.InvokeVoidAsync("rolarParaFim", _areaMensagens);
        }
    }

    [JSInvokable]
    public Task EnviarPeloTeclado(string texto)
    {
        return InvokeAsync(async () =>
        {
            _texto = texto;
            await EnviarAsync();
        });
    }

    private void AlternarMenu() => _menuAberto = !_menuAberto;

    private void FecharMenu() => _menuAberto = false;

    private async Task UsarSugestaoAsync(string sugestao)
    {
        _texto = sugestao;
        await EnviarAsync();
    }

    private async Task EnviarAsync()
    {
        if (!PodeEnviar) return;

        var pergunta = _texto.Trim();
        _texto = string.Empty;

        _mensagens.Add(new ChatMensagem(PapelMensagem.Usuario, pergunta));
        var resposta = new ChatMensagem(PapelMensagem.Assistente, string.Empty);
        _mensagens.Add(resposta);

        _respondendo = true;
        _rolarParaFim = true;
        _resetarAltura = true;
        _cts = new CancellationTokenSource();
        StateHasChanged();

        try
        {
            await foreach (var trecho in Servico.ResponderAsync(pergunta, _cts.Token))
            {
                resposta.Conteudo += trecho;
                _rolarParaFim = true;
                StateHasChanged();
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception)
        {
            resposta.Conteudo = "Ocorreu um erro ao gerar a resposta. Tente novamente.";
        }
        finally
        {
            _respondendo = false;
            _cts?.Dispose();
            _cts = null;
            await SaveConversationAsync();
            StateHasChanged();
        }
    }

    private async Task LoadConversationAsync(Guid? conversationId)
    {
        _mensagens.Clear();
        _conversationId = conversationId;
        _currentConversation = null;

        if (conversationId is not Guid id)
        {
            return;
        }

        _currentConversation = await Historico.ObterAsync(id);
        if (_currentConversation is null)
        {
            Navigation.NavigateTo("/chat");
            return;
        }

        _mensagens.AddRange(_currentConversation.Mensagens);
    }

    private async Task SaveConversationAsync()
    {
        var primeiraMensagem = _mensagens.FirstOrDefault(
            mensagem => mensagem.Papel == PapelMensagem.Usuario);

        if (primeiraMensagem is null)
        {
            return;
        }

        var agora = DateTimeOffset.UtcNow;
        _currentConversation ??= new ChatConversa
        {
            Id = _conversationId ?? Guid.NewGuid(),
            CriadaEm = agora
        };

        var titulo = primeiraMensagem.Conteudo.Trim();
        _currentConversation.Titulo = titulo.Length > 60
            ? $"{titulo[..60].TrimEnd()}..."
            : titulo;
        _currentConversation.AtualizadaEm = agora;
        _currentConversation.Mensagens = [.. _mensagens];
        _conversationId = _currentConversation.Id;

        await Historico.SalvarAsync(_currentConversation);
    }

    private void Parar() => _cts?.Cancel();

    public async ValueTask DisposeAsync()
    {
        _cts?.Cancel();
        _referencia?.Dispose();

        if (_modulo is not null)
        {
            try
            {
                await _modulo.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
        }

        GC.SuppressFinalize(this);
    }
}
