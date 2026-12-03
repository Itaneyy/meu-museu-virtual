"""Formato das requisições e respostas (contrato com o Unity)."""
from typing import Literal

from pydantic import BaseModel, Field


class Mensagem(BaseModel):
    papel: Literal["user", "assistant"]
    texto: str


class PerguntaIn(BaseModel):
    personagem_id: str
    pergunta: str = Field(min_length=1, max_length=500)
    historico: list[Mensagem] = []


class RespostaOut(BaseModel):
    resposta: str
    tempo_ms: int
    modo: Literal["mock", "ollama"]
