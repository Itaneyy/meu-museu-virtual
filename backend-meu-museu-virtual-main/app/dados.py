"""Carrega os JSON dos personagens na memória (sem banco de dados)."""
import json

from .config import PASTA_DADOS

_PERSONAGENS: dict[str, dict] = {}


def carregar() -> int:
    _PERSONAGENS.clear()
    for arq in sorted(PASTA_DADOS.glob("*.json")):
        dados = json.loads(arq.read_text(encoding="utf-8"))
        _PERSONAGENS[dados.get("id", arq.stem)] = dados
    return len(_PERSONAGENS)


def listar() -> list[dict]:
    return [
        {"id": i, "nome": d["nome"], "categoria": d.get("categoria", "")}
        for i, d in _PERSONAGENS.items()
    ]


def obter(personagem_id: str) -> dict | None:
    return _PERSONAGENS.get(personagem_id)
