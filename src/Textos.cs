namespace MapAssist;

/// <summary>Todos os textos do mod visíveis no jogo.</summary>
internal static class Textos
{
    internal const string Titulo = "COLECIONÁVEIS";
    internal const string FaltamJogo = "Faltam no jogo: ";
    internal const string FaltamAqui = "Faltam aqui: ";
    internal const string Aqui = "aqui", Jogo = "jogo";
    internal static readonly string[] Abas = { "Itens", "Exploração", "Áreas", "Opções" };
    internal const string MostrarMarcadores = "Mostrar marcadores";
    internal const string EsconderColetados = "Esconder já coletados";
    internal const string SalasInexploradas = "Salas não exploradas";
    internal const string NaoVerificados = "Locais não verificados";
    internal const string Sino = "Sino na primeira visita";
    internal const string Dicas = "Nome ao passar o cursor";
    internal const string AvisoSino = "O sino só toca para categorias ligadas.";
    internal const string AvisoNaoVerificados = "Locais não verificados podem continuar visíveis depois de encontrados.";
    internal const string Recarregar = "Recarregar configuração";
    internal const string LocalAproximado = "Local aproximado";
    internal const string Legenda = "\"?\" indica itens que não puderam ser confirmados.";
    internal const string SemRastreamento = "Sem rastreamento, fora dos totais: ";
    internal static string Tamanho(int size) => $"Tamanho dos ícones: {size}";

    internal static string Summary(Tally? tally) => tally is not { } t ? "—"
        : $"{t.Missing} de {t.Total}" + (t.Unconfirmed > 0 ? $"  (+{t.Unconfirmed} não confirmados)" : "");

    /// <summary>Forma curta para colunas; "?" indica que parte não pôde ser lida.</summary>
    internal static string Short(Tally? tally) => tally is not { } t ? "—"
        : t.Total == 0 ? "" : t.Missing + (t.Unconfirmed > 0 ? "?" : "");

    internal static string Area(string world) => world switch
    {
        "World_Biome_01_Streets_Poor" => "Ruas de Paris",
        "World_Biome_02_InnocentsCemetery" => "Cemitério dos Inocentes",
        "World_Biome_03_Catacombs" => "Catacumbas",
        "World_Biome_05_NotreDame" => "Notre-Dame",
        "World_Biome_06_MainHall" => "Salão Principal",
        "World_Biome_08_Library" => "Biblioteca",
        "World_Biome_09_ClockTower" => "Torre do Relógio",
        "World_Biome_10_HallOfMirrors" => "Salão dos Espelhos",
        "World_Biome_11_MasterQuarter" => "Aposentos do Mestre",
        _ => world
    };

    internal static string Plural(MarkerKind kind) => kind switch
    {
        MarkerKind.Health => "Corações de vida", MarkerKind.Mana => "Corações de magia",
        MarkerKind.Upgrade => "Livros de ataque/defesa", MarkerKind.Experience => "Fontes de experiência",
        MarkerKind.Keepsake => "Lembranças", MarkerKind.Ability => "Habilidades", MarkerKind.Arcana => "Arcanos",
        MarkerKind.Relic => "Relíquias", MarkerKind.Weapon => "Armas", MarkerKind.Clue => "Pistas",
        MarkerKind.Challenge => "Desafios", MarkerKind.Objective => "Objetivos", MarkerKind.Puzzle => "Enigmas",
        MarkerKind.Lore => "Textos de história", MarkerKind.Secret => "Passagens secretas",
        MarkerKind.Wall => "Paredes quebráveis", _ => ""
    };

    internal static string Singular(MarkerKind kind) => kind switch
    {
        MarkerKind.Health => "Coração de vida", MarkerKind.Mana => "Coração de magia",
        MarkerKind.Upgrade => "Melhoria permanente", MarkerKind.Experience => "Fonte de experiência",
        MarkerKind.Keepsake => "Lembrança", MarkerKind.Ability => "Habilidade", MarkerKind.Arcana => "Arcano",
        MarkerKind.Relic => "Relíquia", MarkerKind.Weapon => "Arma", MarkerKind.Clue => "Pista",
        MarkerKind.Challenge => "Desafio", MarkerKind.Objective => "Objetivo", MarkerKind.Puzzle => "Enigma",
        MarkerKind.Lore => "Texto de história", MarkerKind.Secret => "Passagem secreta",
        MarkerKind.Wall => "Parede quebrável", _ => "Marcador"
    };

    /// <summary>Descrições genéricas do catálogo (não são nomes oficiais de itens).</summary>
    internal static bool TryMarkerName(string name, out string translated)
    {
        translated = name.ToLowerInvariant() switch
        {
            "combat room" => "Sala de combate", "platforming challenge" => "Desafio de plataforma",
            "lore" => "Texto de história", "note" => "Anotação", "bell" => "Sino",
            "cursed horologium" => "Horológio amaldiçoado", "gate to the catacombs" => "Portão das Catacumbas",
            "notre-dame painting" => "Pintura de Notre-Dame", "one-way mirror" => "Espelho de mão única",
            "overgrown oak" => "Carvalho tomado pela mata", "alucard portrait puzzle" => "Enigma do retrato de Alucard",
            "clue: star chart" => "Pista: mapa estelar", "great organ" => "Grande órgão", "puzzle" => "Enigma",
            "scales of justice" => "Balança da justiça", "stained glass gallery" => "Galeria de vitrais",
            "star chart" => "Mapa estelar", "the builder arcana puzzle" => "Enigma do arcano do Construtor",
            "hidden area" => "Área escondida", "illusory wall" => "Parede ilusória",
            "break from the east" => "Quebre pelo lado leste", "break from the west" => "Quebre pelo lado oeste",
            "breakable wall" => "Parede quebrável", _ => ""
        };
        return translated.Length > 0;
    }
}
