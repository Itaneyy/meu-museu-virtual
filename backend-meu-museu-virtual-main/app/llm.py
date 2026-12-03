"""Comunicação com o Ollama (IA local) ou resposta falsa (modo mock)."""
import httpx

from . import config


class LLMIndisponivel(Exception):
    pass


async def gerar(mensagens: list[dict], personagem_nome: str, pergunta: str) -> tuple[str, str]:
    """Retorna (resposta, modo)."""
    if config.USAR_MOCK:
        return (
            f"[MOCK] Resposta de teste sobre {personagem_nome}. Você perguntou: \"{pergunta}\"",
            "mock",
        )

    corpo = {
        "model": config.OLLAMA_MODELO,
        "messages": mensagens,
        "stream": False,
        "options": {"temperature": config.TEMPERATURA},
    }
    try:
        async with httpx.AsyncClient(timeout=config.TIMEOUT_S) as cliente:
            r = await cliente.post(f"{config.OLLAMA_URL}/api/chat", json=corpo)
            r.raise_for_status()
            return r.json()["message"]["content"].strip(), "ollama"
    except httpx.TimeoutException as e:
        raise LLMIndisponivel("O guia demorou demais para responder.") from e
    except (httpx.HTTPError, KeyError) as e:
        raise LLMIndisponivel(
            "Não consegui falar com o Ollama. Ele está rodando e o modelo foi baixado?"
        ) from e
