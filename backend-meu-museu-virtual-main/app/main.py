"""API do Museu Virtual Inteligente.

Rodar:  uvicorn app.main:app --host 0.0.0.0 --port 8000
Docs:   http://localhost:8000/docs
"""
import json
import time
from contextlib import asynccontextmanager
from datetime import datetime

from fastapi import FastAPI, HTTPException

from . import config, dados, llm, prompt
from .schemas import PerguntaIn, RespostaOut


@asynccontextmanager
async def lifespan(app: FastAPI):
    qtd = dados.carregar()
    modo = "MOCK" if config.USAR_MOCK else f"OLLAMA ({config.OLLAMA_MODELO})"
    print(f"[museu] {qtd} personagens carregados | modo: {modo}")
    yield


app = FastAPI(title="Museu Virtual Inteligente", lifespan=lifespan)


def _salvar_log(registro: dict) -> None:
    if not config.SALVAR_LOGS:
        return
    try:
        config.PASTA_LOGS.mkdir(exist_ok=True)
        with open(config.PASTA_LOGS / "perguntas.jsonl", "a", encoding="utf-8") as f:
            f.write(json.dumps(registro, ensure_ascii=False) + "\n")
    except OSError:
        pass  # log nunca deve derrubar a API


@app.get("/")
def raiz():
  return {
      "projeto": "Museu Virtual Inteligente",
      "status": "online",
      "documentacao": "/docs",
  }

@app.get("/ping")
def ping():
    return {"status": "ok", "modo": "mock" if config.USAR_MOCK else "ollama"}


@app.get("/personagens")
def listar_personagens():
    return dados.listar()


@app.get("/personagens/{personagem_id}")
def obter_personagem(personagem_id: str):
    p = dados.obter(personagem_id)
    if p is None:
        raise HTTPException(404, f"Personagem '{personagem_id}' não encontrado.")
    return {k: p[k] for k in ("id", "nome", "categoria", "biografia_resumida")}


@app.post("/perguntar", response_model=RespostaOut)
async def perguntar(req: PerguntaIn):
    p = dados.obter(req.personagem_id)
    if p is None:
        raise HTTPException(404, f"Personagem '{req.personagem_id}' não encontrado.")

    mensagens = prompt.montar_mensagens(p, req.pergunta, req.historico)
    inicio = time.perf_counter()
    try:
        resposta, modo = await llm.gerar(mensagens, p["nome"], req.pergunta)
    except llm.LLMIndisponivel as e:
        raise HTTPException(503, str(e))
    tempo_ms = int((time.perf_counter() - inicio) * 1000)

    _salvar_log({
        "quando": datetime.now().isoformat(timespec="seconds"),
        "personagem": req.personagem_id,
        "pergunta": req.pergunta,
        "resposta": resposta,
        "tempo_ms": tempo_ms,
        "modo": modo,
    })
    return RespostaOut(resposta=resposta, tempo_ms=tempo_ms, modo=modo)
