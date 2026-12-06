using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace NovaAI.Components.Pages.Configracao
{
    public partial class Settings
    {
        private bool _showSuccessAlert = false;

        // Seções colapsáveis
        private bool _expandedGeneral = true;
        private bool _expandedAppearance = false;
        private bool _expandedAI = false;
        private bool _expandedConnections = false;

        // Geral
        private string _selectedLanguage = "pt-BR";
        private string _workspaceName = "NovaAI Core Environment";
        private bool _shareAnalytics = true;
        private bool _autoUpdate = true;

        // Aparência
        private string _theme = "dark";
        private int _glowIntensity = 65;
        private bool _enableAnimations = true;

        // IA
        private string _selectedModel = "nova-pro-v2";
        private double _temperature = 0.7;
        private string _systemPrompt = "Você é um assistente especialista de elite em desenvolvimento web, engenharia de software e arquiteturas modernas baseadas em Blazor e .NET.";

        // Conexões
        private string _apiUrl = "https://novaai.dev.localhost:7216/api/v1";
        private string _apiKey = "nv-live_8f93a7bc2104e4918e72";
        private bool _verifySsl = true;

        private async Task SaveChanges()
        {
            _showSuccessAlert = true;
            await JS.InvokeVoidAsync("console.log", "Configurações salvas com sucesso!");
            StateHasChanged();
        }

        private void RestoreDefaults()
        {
            _selectedLanguage = "pt-BR";
            _workspaceName = "NovaAI Core Environment";
            _shareAnalytics = true;
            _autoUpdate = true;
            _theme = "dark";
            _glowIntensity = 65;
            _enableAnimations = true;
            _selectedModel = "nova-pro-v2";
            _temperature = 0.7;
            _systemPrompt = "Você é um assistente especialista de elite em desenvolvimento web...";
            _apiUrl = "https://novaai.dev.localhost:7216/api/v1";
            _apiKey = "nv-live_8f93a7bc2104e4918e72";
            _verifySsl = true;
            _showSuccessAlert = false;
            StateHasChanged();
        }

        private async Task CopyApiKey()
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", _apiKey);
        }
    }
}