"""Configurações do backend. Valores podem ser trocados pelo arquivo .env."""
import os
from pathlib import Path

from dotenv import load_dotenv

RAIZ = Path(__file__).resolve().parent.parent
load_dotenv(RAIZ / ".env")

PASTA_DADOS = RAIZ / "dados"
PASTA_LOGS = RAIZ / "logs"


def _bool(nome: str, padrao: bool) -> bool:
    return os.getenv(nome, str(padrao)).strip().lower() in ("1", "true", "sim", "yes")


USAR_MOCK = _bool("USAR_MOCK", True)
OLLAMA_URL = os.getenv("OLLAMA_URL", "http://localhost:11434")
OLLAMA_MODELO = os.getenv("OLLAMA_MODELO", "qwen2.5:7b")
TEMPERATURA = float(os.getenv("TEMPERATURA", "0.2"))
TIMEOUT_S = float(os.getenv("TIMEOUT_S", "90"))
MAX_HISTORICO = int(os.getenv("MAX_HISTORICO", "6"))
SALVAR_LOGS = _bool("SALVAR_LOGS", True)
