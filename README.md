# Meu Museu Virtual

Museu inteligente em Realidade Virtual com interação multimodal e IA. O visitante
explora o museu no Meta Quest, interage com as obras e conversa com um assistente
de IA que explica os personagens históricos expostos.

Protótipo funcional (MVP) desenvolvido para a disciplina de Interação
Humano-Computador. Os dados são **simulados e sem persistência**, e o foco está na
interface e na interação do usuário.

---

## Como o projeto funciona

O sistema tem **três partes que precisam estar rodando juntas**:

1. **Cliente VR (Unity):** o museu em si. Roda no Unity (ou no Meta Quest) e se
   comunica com o backend por HTTP.
2. **Backend (API):** recebe as perguntas do visitante, monta o contexto da obra e
   consulta o modelo de IA.
3. **Modelo de IA local (Ollama, `qwen2.5:7b`):** gera as respostas, rodando no
   próprio computador.

Sem o backend e o Ollama rodando, o museu abre normalmente, mas o chat com a IA
não responde.

```mermaid
flowchart LR
    V["Visitante<br/>Meta Quest"] -->|"controles, teleporte, chat"| U["Unity<br/>MuseuPrincipal"]
    U -->|"HTTP<br/>http://localhost:8000"| B["Backend / API"]
    B -->|"prompt + contexto da obra"| IA["Ollama<br/>qwen2.5:7b"]
    IA --> B
    B -->|"resposta"| U
    U -->|"texto no painel de chat"| V
```

Mais detalhes sobre o backend estão em
[`backend-meu-museu-virtual-main/`](https://github.com/Itaneyy/meu-museu-virtual/tree/main/backend-meu-museu-virtual-main).

### O que tem no museu

- **3 obras/personagens:** Nefertiti, Júlio César e Alexandre, o Grande, cada um
  com um painel de nome, período e descrição.
- **Chat com IA:** o visitante escolhe uma pergunta sobre a obra e recebe a
  resposta gerada pela IA.
- **Locomoção por teleporte** pelo chão do museu.

### Modalidades de interação

1. **Toque/apontar com raio (seleção):** o visitante aponta o controle para uma
   obra e a seleciona, o que abre o painel e o chat.
2. **Feedback visual:** o sistema destaca a obra com um contorno durante a
   interação.
3. **Feedback háptico:** o controle vibra durante a interação.

---

## Estrutura do repositório

```
.
├── README.md
├── .gitignore
├── .gitattributes                    # Git LFS para assets pesados
├── unity/                            # Projeto Unity (cena MuseuPrincipal)
└── backend-meu-museu-virtual-main/   # Backend (API)
```

---

## Como rodar

### Pré-requisitos

| Ferramenta | Observação |
|---|---|
| Git e Git LFS | Instale o Git LFS **antes** de clonar |
| Unity (via Unity Hub) | Use a versão indicada em `unity/ProjectSettings/ProjectVersion.txt`, com o módulo Android Build Support |
| Ollama | Com o modelo `qwen2.5:7b` baixado |
| Meta Quest | Opcional. Com modo desenvolvedor ativado, para rodar no headset |

### 1. Clonar o repositório

```bash
git lfs install
git clone https://github.com/Itaneyy/meu-museu-virtual.git
cd meu-museu-virtual
```

> Sem o Git LFS, os modelos 3D e texturas vêm como arquivos de texto pequenos e a
> cena abre quebrada.

### 2. Instalar o modelo de IA (Ollama)

Instale o [Ollama](https://ollama.com) e baixe o modelo:

```bash
ollama pull qwen2.5:7b
```

O modelo é pesado: o computador precisa ter memória livre suficiente (em geral,
pelo menos 8 GB de RAM). A primeira resposta pode demorar enquanto o modelo é
carregado.

### 3. Rodar o backend

Siga o passo a passo em
[`backend-meu-museu-virtual-main/README.md`](backend-meu-museu-virtual-main/README.md).
**Rode o backend antes de abrir o Unity.** Ele deve ficar disponível em
`http://localhost:8000`.

### 4. Abrir o projeto no Unity

1. No **Unity Hub**, clique em **Add → Add project from disk** e selecione a
   pasta `unity/`.
2. Abra com a versão do Unity indicada em `ProjectSettings/ProjectVersion.txt`.
   Na primeira abertura, o Unity recria a pasta `Library/`, e isso pode levar
   alguns minutos.
3. No painel **Project**, abra a cena `MuseuPrincipal`.
4. Confira que o objeto **API** na cena aponta para o endereço do backend
   (`baseUrl`, por padrão `http://localhost:8000`).
5. Aperte **Play**.

> O projeto **precisa ser aberto pelo Unity**. Não é um executável que se roda
> direto da pasta.

### 5. Rodar no Meta Quest

Há duas formas:

- **Quest Link / Air Link (mais simples):** conecte o Quest ao PC, ative o Link e
  aperte Play no Unity. Aqui o `localhost:8000` continua funcionando, pois o
  código roda no PC.
- **App instalado no Quest (build APK):** em *File → Build Settings*, escolha
  Android e faça o build. **Atenção:** dentro do headset, `localhost` aponta
  para o próprio Quest, e não para o seu PC. Troque o `baseUrl` do objeto **API**
  pelo IP do computador na rede (ex.: `http://192.168.0.10:8000`), com o PC e o
  Quest na **mesma rede Wi-Fi**, e libere a porta 8000 no firewall. O backend e o
  Ollama continuam rodando no PC.

### Controles no Quest

| Ação | Como |
|---|---|
| Teleportar | Empurre o direcional (thumbstick) para frente, aponte para o chão e solte |
| Selecionar uma obra | Aponte o raio para a obra e use o gatilho |
| Fazer uma pergunta no chat | Aponte o raio para uma das opções e use o gatilho |

---

## Uso de IA

O uso de IA neste projeto, no desenvolvimento e na execução, está declarado no
relatório técnico.

## Autor

NOME: Itaney A.Filho — Interação Humano-Computador — Instituto Federal do Sudeste de Minas
Gerais — 2026