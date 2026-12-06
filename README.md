# NovaAI

Aplicação pessoal de chat construída com Blazor e ASP.NET Core. A interface usa tema escuro, navegação lateral, página de configurações e histórico local de conversas.

## Requisitos

- .NET SDK 10
- Navegador moderno com JavaScript habilitado

## Executar localmente

Na pasta do projeto:

```powershell
dotnet restore
dotnet run --launch-profile http
```

O perfil HTTP está configurado em `Properties/launchSettings.json` para `http://novaai.dev.localhost:5265`. Também há um perfil HTTPS em `https://novaai.dev.localhost:7216`; ele pode exigir um certificado de desenvolvimento confiável.

Para compilar:

```powershell
dotnet build
```

## Páginas

| Rota | Descrição |
| --- | --- |
| `/` | Chat principal |
| `/chat` | Histórico de conversas em cards |
| `/chat/{id}` | Abre uma conversa salva |
| `/chat/new/{id}` | Inicia uma conversa nova |
| `/configuracoes` | Preferências e configurações da interface |
| `/home` | Página inicial de exemplo |

## Como funciona

- O chat principal está em `Components/Pages/Chat/ChatPrincipal.razor`.
- O histórico é exibido por `Components/Pages/Chat/ChatHistory.razor`.
- As conversas são salvas no `localStorage` do navegador, usando a chave `novaai.chat-history.v1`. Elas não são sincronizadas entre navegadores ou dispositivos; limpar os dados do navegador também remove o histórico.
- `Services/ChatHistoryStore.cs` acessa o armazenamento local por meio de `wwwroot/js/chatHistory.js`.
- As respostas vêm de `ChatServiceFake`, registrado em `Program.cs`, e são simuladas. O projeto ainda não está conectado a um provedor real de IA.
- A página de configurações apresenta controles de interface; o botão de salvar não persiste as preferências em um servidor.

## Organização do código

- `Components/Layout/`: layout e navegação lateral.
- `Components/Pages/`: páginas Razor do chat, histórico e configurações.
- `Models/`: modelos de conversa e mensagem.
- `Services/`: serviço de resposta do chat e armazenamento do histórico.
- `wwwroot/app.css`: tema, variáveis visuais e estilos globais.
- `wwwroot/js/`: módulos JavaScript usados pela interface.

## Dados e segredos

Não coloque chaves de API ou credenciais no código nem as envie ao Git. O `.gitignore` exclui saídas de compilação e arquivos locais de configuração, mas não detecta credenciais escritas diretamente em arquivos de código. Antes de compartilhar o projeto, revise qualquer valor de chave e use configuração local ou variáveis de ambiente.

## Testes

Não há um projeto de testes dedicado no repositório. A verificação disponível é a compilação com `dotnet build`.
