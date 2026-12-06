const storageKey = "novaai.chat-history.v1";

export function listar() {
    const storedConversations = localStorage.getItem(storageKey);
    return storedConversations ? JSON.parse(storedConversations) : [];
}

export function salvar(conversations) {
    localStorage.setItem(storageKey, JSON.stringify(conversations));
}
