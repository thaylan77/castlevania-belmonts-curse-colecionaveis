<h1 align="center">Colecionáveis PT-BR</h1>

<p align="center">
  <b>Quantos colecionáveis ainda faltam em Castlevania: Belmont's Curse, e onde eles estão.</b><br>
  Contador do jogo inteiro, contador por área e marcadores no mapa, tudo em português.
</p>

<p align="center">
  <a href="../../releases/latest"><img alt="Versão 1.0.1" src="https://img.shields.io/badge/vers%C3%A3o-1.0.1-c9a227"></a>
  <img alt="Jogo 1.1.5" src="https://img.shields.io/badge/jogo-1.1.5-8b1a1a">
  <img alt="BepInEx 6 IL2CPP" src="https://img.shields.io/badge/BepInEx-6%20IL2CPP-4b5563">
  <img alt="Windows" src="https://img.shields.io/badge/Windows-Steam-0078d4">
  <a href="LICENSE"><img alt="Licença MIT" src="https://img.shields.io/badge/licen%C3%A7a-MIT-2ea44f"></a>
</p>

<p align="center">
  <img src="docs/imagens/mapa-e-painel.jpg" width="900" alt="Mapa de Notre-Dame com o painel aberto na aba Áreas: faltam 81 de 354 colecionáveis no jogo e 14 de 54 na área">
</p>

**Navegação:** [O que faz](#o-que-faz) · [Instalação](#instalação) · [Como usar](#como-usar) · [Como a contagem funciona](#como-a-contagem-funciona) · [Configuração](#configuração) · [Problemas comuns](#problemas-comuns) · [Compilar](#compilar) · [Créditos](#créditos)

> [!WARNING]
> O mod e as imagens desta página revelam a localização de segredos e nomes de áreas e itens.

## O que faz

- **Total do jogo inteiro:** quantos dos 354 colecionáveis ainda faltam no seu save, sem precisar visitar cada mapa.
- **Total por área:** uma tabela com as nove áreas, para decidir aonde ir.
- **Marcadores no mapa:** cada item pendente aparece com o ícone do próprio jogo e some quando você o coleta.
- **Nome ao passar o cursor:** usa o nome oficial do item, no idioma escolhido no jogo.
- **Exploração à parte:** paredes quebráveis, passagens secretas, desafios, enigmas e textos de história têm um total separado.
- **Funciona com um save em andamento:** o que você já coletou é reconhecido na hora.
- **Não altera o save.** O mod só lê o progresso. O que ele mesmo precisa lembrar fica em arquivos próprios.

<table>
  <tr>
    <th>Itens</th>
    <th>Exploração</th>
    <th>Áreas</th>
  </tr>
  <tr>
    <td valign="top"><img src="docs/imagens/painel-itens.jpg" width="270" alt="Aba Itens, com quantos faltam de cada tipo na área e no jogo"></td>
    <td valign="top"><img src="docs/imagens/painel-exploracao.jpg" width="270" alt="Aba Exploração, com desafios, passagens secretas e paredes quebráveis"></td>
    <td valign="top"><img src="docs/imagens/painel-areas.jpg" width="270" alt="Aba Áreas, com os totais das nove áreas"></td>
  </tr>
</table>

<p align="center">
  <img src="docs/imagens/nome-do-item.jpg" width="412" alt="Cursor sobre um marcador mostrando Bebida de Bruxa, Relíquia"><br>
  <sub>Passe o cursor sobre um marcador para ver o que é.</sub>
</p>

## Instalação

**Requisitos:** Castlevania: Belmont's Curse na Steam (Windows) e [BepInEx 6 para Unity IL2CPP x64](https://builds.bepinex.dev/projects/bepinex_be), build 788. O BepInEx 5 e as versões Mono não servem.

1. **Faça uma cópia do seu save.** O mod não o altera, mas é um bom hábito antes de instalar qualquer mod. Ele fica em:
   ```
   %USERPROFILE%\AppData\LocalLow\KONAMI\Castlevania Belmont's Curse
   ```
2. **Feche o jogo** e abra a pasta dele. Na Steam: botão direito no jogo → *Gerenciar* → *Ver arquivos locais*.
3. **Instale o BepInEx**, se ainda não tiver: extraia o ZIP dele nessa pasta, ao lado de `Castlevania Belmont's Curse.exe`.
4. **Baixe o mod** em [Releases](../../releases/latest) e extraia o ZIP na mesma pasta.
5. **Abra o jogo.** A primeira abertura com o BepInEx demora mais, porque ele gera arquivos de apoio.

A pasta deve ficar assim:

```
Castlevania Belmont's Curse\
├── Castlevania Belmont's Curse.exe
├── winhttp.dll                     ← BepInEx
├── doorstop_config.ini             ← BepInEx
├── dotnet\                         ← BepInEx
└── BepInEx\
    └── plugins\
        └── Colecionaveis.dll       ← este mod
```

> [!IMPORTANT]
> Não use junto com o Map Secrets. Este mod é uma adaptação dele e o substitui.

### Atualizar e remover

- **Atualizar:** substitua `BepInEx\plugins\Colecionaveis.dll`. Suas configurações são mantidas.
- **Remover o mod:** apague `BepInEx\plugins\Colecionaveis.dll`.
- **Remover também o BepInEx:** apague `BepInEx`, `dotnet`, `winhttp.dll`, `doorstop_config.ini` e `.doorstop_version`. Isso desativa todos os seus mods.

## Como usar

Abra o mapa da área. O painel aparece no canto inferior esquerdo com os dois totais.

| Tecla | O que faz |
|:---:|---|
| **F4** | Abre ou recolhe o painel completo |
| **F6** | Liga ou desliga todos os marcadores |
| **F7** | Corações de vida |
| **F8** | Corações de magia |
| **F10** | Passagens secretas |

Os atalhos funcionam com o mapa aberto. Clique em uma categoria para mostrar ou esconder os marcadores dela. **Os filtros mudam só os ícones, nunca os totais.**

Os colecionáveis já vêm ligados. As categorias de exploração vêm desligadas, para não encher o mapa.

Um sino toca na primeira vez que você entra em uma sala com itens pendentes. Dá para desligar na aba *Opções*.

<p align="center">
  <img src="docs/imagens/area-inteira.jpg" width="900" alt="Mapa afastado de Notre-Dame com os marcadores dos itens que faltam">
</p>

## Como a contagem funciona

### Colecionáveis: 354

| Tipo | Total | | Tipo | Total |
|---|---:|---|---|---:|
| Fontes de experiência | 147 | | Corações de vida | 24 |
| Relíquias | 44 | | Corações de magia | 24 |
| Pistas | 39 | | Arcanos | 13 |
| Livros de ataque/defesa | 28 | | Habilidades | 5 |
| Armas | 25 | | Lembranças | 5 |

### Exploração: 237

| Tipo | Total |
|---|---:|
| Paredes quebráveis | 100 |
| Passagens secretas | 76 |
| Desafios | 50 |
| Textos de história | 8 |
| Enigmas | 2 |
| Objetivos | 1 |

### As regras

- **Item com dois locais conta uma vez.** Oito itens podem ser obtidos em mais de um ponto; pegar em um deles conclui os dois.
- **110 pontos ficam fora dos totais.** O jogo não registra a conclusão deles de um jeito que o mod consiga ler. Eles aparecem no mapa, mas, se contassem, o número nunca chegaria a zero.
- **"?" significa não confirmado.** O mod não conseguiu ler o estado e não finge que sabe.
- **Textos de história** só são reconhecidos quando lidos com o mod instalado.
- **Não é a porcentagem do jogo.** O jogo usa um critério próprio, que inclui outras coisas.

<details>
<summary><b>O que já foi verificado, e o que não foi</b></summary>

<br>

Verificado no jogo, na versão 1.1.5 (build 27097039 da Steam), com um save avançado:

- Corações de vida, corações de magia e relíquias bateram com o inventário do próprio jogo.
- A soma das áreas bateu com o total do jogo.
- O progresso das outras áreas é lido sem abrir o mapa delas.

As regras de contagem têm testes automáticos. Ainda não houve teste sistemático com vários saves, com controle, em outras lojas ou no Linux/Proton.

</details>

## Configuração

Quase tudo está na aba *Opções* do painel. O arquivo completo é criado na primeira execução:

```
BepInEx\config\belmont.colecionaveis.ptbr.cfg
```

| Seção | Opção | Padrão | O que faz |
|---|---|:---:|---|
| `Hotkeys` | `Menu`, `Overlay`, `Health`, `Mana`, `Secrets` | `F4`, `F6`, `F7`, `F8`, `F10` | Atalhos. `None` desativa |
| `Markers` | `Enabled` | `true` | Mostra os marcadores |
| `Markers` | uma opção por categoria | | Mostra ou esconde cada tipo |
| `Filters` | `HideCollected` | `true` | Esconde o que já foi coletado |
| `Filters` | `ShowUnexplored` | `true` | Inclui salas ainda não exploradas |
| `Filters` | `ShowUnverified` | `false` | Inclui locais aproximados |
| `Display` | `ShowControls` | `true` | Mostra o painel no mapa |
| `Display` | `MarkerTooltips` | `true` | Mostra o nome ao passar o cursor |
| `Display` | `IconSize` | `40` | Tamanho dos ícones, de 12 a 80 |
| `Notifications` | `FirstVisitBell` | `true` | Sino na primeira visita |
| `Notifications` | `BellVolume` | `0.25` | Volume do sino, de 0 a 1 |

Depois de editar o arquivo, clique em *Recarregar configuração* no painel ou reinicie o jogo.

## Problemas comuns

<details>
<summary><b>O painel não aparece no mapa</b></summary>

<br>

Veja se existe `BepInEx\LogOutput.log` na pasta do jogo.

- **Não existe:** o BepInEx não carregou. Confirme que `winhttp.dll` está ao lado do executável e que você baixou a versão IL2CPP x64.
- **Existe:** procure por `Colecionáveis PT-BR`. Se não aparecer, a DLL está na pasta errada.

</details>

<details>
<summary><b>Uma janela preta de texto abre junto com o jogo</b></summary>

<br>

É o console do BepInEx. Para desligar, abra `BepInEx\config\BepInEx.cfg`, encontre a seção `[Logging.Console]` e troque para `Enabled = false`.

</details>

<details>
<summary><b>O jogo travou na cena depois da luta contra o Doppelgänger</b></summary>

<br>

[Outros jogadores relataram o mesmo travamento no Steam](https://steamcommunity.com/app/4231820/discussions/0/562545740485929860/), e os registros de um caso com este mod instalado não mostraram participação dele. O que ajudou jogadores:

1. Feche o jogo e abra de novo, voltando ao último save.
2. Desligue o tremor de tela nas configurações antes da luta.
3. Vença o chefe, absorva o arcano e pule a cena seguinte.

</details>

<details>
<summary><b>O jogo atualizou e algo parou de funcionar</b></summary>

<br>

O catálogo de itens foi feito para a versão 1.1.5. Em outra versão o mod tenta carregar mesmo assim e avisa no log, mas a contagem pode ficar errada. Para voltar a jogar sem ele, apague `Colecionaveis.dll`.

</details>

<details>
<summary><b>Um item que já peguei continua aparecendo</b></summary>

<br>

Passe o cursor sobre o marcador. Se aparecer *Conclusão não rastreada*, é um dos 110 pontos que o mod não consegue detectar. Nos outros casos, feche e abra o mapa. Se continuar, [abra uma issue](../../issues) com o nome do item, a área e o arquivo `BepInEx\LogOutput.log`.

</details>

## Compilar

Você precisa do [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) e do jogo instalado, aberto ao menos uma vez com o BepInEx. É nessa abertura que surgem as bibliotecas usadas na compilação, que não fazem parte deste repositório.

```powershell
# Só os testes; não precisa do jogo
dotnet run --project tests\MapAssist.Tests.csproj

# Testa, compila e gera o ZIP em dist\
powershell -ExecutionPolicy Bypass -File scripts\empacotar.ps1
```

Se o jogo estiver em outra pasta, acrescente `-GamePath "D:\Jogos\Castlevania Belmont's Curse"`.

| Arquivo | Responsabilidade |
|---|---|
| [`src/ProgressTotals.cs`](src/ProgressTotals.cs) | Regras de contagem: jogo, área e categoria |
| [`src/Textos.cs`](src/Textos.cs) | Todos os textos em português |
| [`src/ItemNames.cs`](src/ItemNames.cs) | Nomes oficiais dos itens no idioma do jogo |
| [`src/FilterMenu.cs`](src/FilterMenu.cs) | Painel e abas |
| [`src/MapOverlay.cs`](src/MapOverlay.cs) | Marcadores no mapa |
| [`src/SaveState.cs`](src/SaveState.cs) | Leitura do progresso no save |
| [`data/markers.json`](data/markers.json) | Catálogo com 709 pontos |
| [`tests/`](tests) | Testes das regras e do catálogo |
| [`tools/`](tools) | Scripts do projeto original para refazer o catálogo |

## Créditos

- **[Map Secrets](https://github.com/olbo/castlevania-belmonts-curse-map-secrets), de Oliver Atkinson.** Este projeto é uma adaptação da versão 0.1.10. O catálogo, os marcadores e a leitura do save vêm de lá, e o histórico de commits foi preservado.
- **[BepInEx](https://github.com/BepInEx/BepInEx)**, que torna o mod possível.
- **[Gamer Guides](https://www.gamerguides.com/castlevania-belmonts-curse/maps)**, usado pelo projeto original para conferir locais.

**O que esta adaptação acrescenta:** total do jogo inteiro, totais por área, regra para itens repetidos, aba *Áreas*, nomes oficiais no idioma do jogo e interface em português.

## Licença

Distribuído sob a [licença MIT](LICENSE), a mesma do projeto original.

Projeto de fã, sem vínculo com a Konami. Castlevania e as imagens do jogo pertencem aos seus donos. Nenhum arquivo do jogo é distribuído aqui.
