export function inicializar(textarea, dotNetRef) {
    if (!textarea) return;

    textarea.addEventListener('input', () => ajustarAltura(textarea));

    textarea.addEventListener('keydown', (e) => {
        if (e.key === 'Enter' && !e.shiftKey && !e.isComposing) {
            e.preventDefault();
            dotNetRef.invokeMethodAsync('EnviarPeloTeclado', textarea.value);
        }
    });

    textarea.focus();
}

export function ajustarAltura(textarea) {
    if (!textarea) return;
    textarea.style.height = 'auto';
    textarea.style.height = Math.min(textarea.scrollHeight, 240) + 'px';
}

export function rolarParaFim(elemento) {
    if (!elemento) return;
    elemento.scrollTop = elemento.scrollHeight;
}