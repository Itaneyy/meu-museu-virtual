# Backend: Museu Virtual Inteligente

API em FastAPI que recebe perguntas do app Unity (Meta Quest) e responde com uma IA local (Ollama + Qwen),
usando apenas os dados dos personagens em `dados/*.json`. Sem banco de dados e sem persistência.

## Arquitetura

```
Meta Quest (Unity) --HTTP/Wi-Fi--> FastAPI :8000 --HTTP local--> Ollama :11434 (Qwen)
                                       |
                                  dados/*.json (carregados na memória)
```

| Arquivo | Responsabilidade |
|---|---|
| `app/main.py` | Rotas e log das perguntas |
| `app/config.py` | Configurações (modo mock, modelo, temperatura...) lidas do `.env` |
| `app/dados.py` | Carrega os JSON dos personagens |
| `app/prompt.py` | Prompt de sistema (regras) + contexto + histórico |
| `app/llm.py` | Chamada ao Ollama ou resposta falsa (mock) |
| `app/schemas.py` | Formato das requisições/respostas |
| `dados/` | Um JSON por personagem |
| `scripts-c/` | Scripts C# para copiar ao projeto Unity |
| `logs/` | `perguntas.jsonl` gerado nos testes (ignorado pelo git) |

### Rotas
| Rota | Função |
|---|---|
| `GET /ping` | Teste de conexão |
| `GET /personagens` | Lista de personagens |
| `GET /personagens/{id}` | Resumo de um personagem |
| `POST /perguntar` | `{personagem_id, pergunta, historico}` → `{resposta, tempo_ms, modo}` |

O histórico vem do Unity a cada pergunta (servidor sem estado). Ao fechar o painel, o Unity zera a lista e a conversa "reseta".

## Instalação (Windows)

```powershell
python -m venv .venv
.venv\Scripts\activate
pip install -r requirements.txt
copy .env.example .env
uvicorn app.main:app --host 0.0.0.0 --port 8000
```

Linux/Mac: `source .venv/bin/activate` e `cp .env.example .env`.

Teste: abra http://localhost:8000/docs.

## Modos
- **Mock** (`USAR_MOCK=true`): respostas falsas, para desenvolver em casa.
- **Ollama** (`USAR_MOCK=false`): no PC do projeto.
  ```
  ollama pull qwen2.5:7b      # ou qwen2.5:3b
  ```
  Ajuste `OLLAMA_MODELO` no `.env`.

## Rede com o Quest
- Rodar com `--host 0.0.0.0`.
- Liberar a porta 8000 no firewall do Windows.
- PC e Quest na mesma rede (sem isolamento de clientes). Use `ipconfig` para o IP do PC.

## Uso de IA
Prompts e artefatos de IA usados no desenvolvimento devem ser registrados neste repositório
e declarados em Agradecimentos no relatório.
