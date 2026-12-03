# Scripts C# (Unity)

Copie esta pasta inteira para `Assets/Scripts/` do projeto Unity no computador do projeto.

| Script | Onde colocar | Função |
|---|---|---|
| `ApiClient` | GameObject "Api" | Chamadas HTTP (`/ping`, `/perguntar`). Preencha `baseUrl` |
| `ObraInfo` | Em cada peça | `personagemId`, nome e texto do painel; abre o chat |
| `ChatPainel` | No painel de chat | Balões, histórico, "pensando...", reset ao fechar/afastar |
| `PainelSeguirCabeca` | Raiz do painel | Painel centralizado embaixo, seguindo a cabeça com suavidade |
| `ScrollThumbstick` | No painel | Rolagem com o analógico do controle |
| `OlharObra` | Qualquer objeto | Modalidade olhar (raycast da cabeça) |
| `HapticFeedback` | (estático) | Vibração do controle |
| `PingTeste` | Cena de teste | Teste de rede no Quest |

**Pacotes necessários:** TextMeshPro, Input System, XR Interaction Toolkit (+ Meta XR SDK ou OpenXR).

**Ligações no Inspector**
- `Interactable` da peça: evento *Select Entered* → `ObraInfo.AoSelecionar`.
- Botão **X**: OnClick → `ChatPainel.Fechar`.
- Botões de pergunta pronta: OnClick → `ChatPainel.PerguntarPronta` com o texto da pergunta.
- Canvas do painel: trocar `GraphicRaycaster` por `TrackedDeviceGraphicRaycaster` e usar o *XR UI Input Module* no EventSystem.
- Android: *Player Settings > Other Settings > Allow downloads over HTTP = Always allowed*.
- Colliders nas peças (necessários para o olhar e para o Interactable).

Os scripts foram escritos sem o Unity aberto; podem aparecer pequenos ajustes de nome/versão na primeira compilação.
