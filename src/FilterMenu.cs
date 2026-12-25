using BepInEx.Configuration;
using RedWine.ResourceManagement;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MapAssist;

// A separate canvas keeps the game's map navigation and selectable list intact.
// Font and checkbox sprites are borrowed from installed game assets, never copied.
internal sealed class FilterMenu
{
    private static readonly Color Gold = new(0.914f, 0.8f, 0.518f, 1f);
    private static readonly Color Parchment = new(0.85f, 0.79f, 0.67f, 1f);
    private readonly GameObject root;
    private readonly RectTransform panel;
    private readonly GameObject[] pages = new GameObject[4];
    private readonly List<(TextMeshProUGUI Label, int Index)> tabs = new();
    private readonly MarkerIcons icons;
    private int page;
    private readonly TextMeshProUGUI sizeLabel;
    private const float Width = 460, Height = 572, Collapsed = 112;
    private readonly TextMeshProUGUI gameTotal, areaTotal, exploration, untracked;
    private readonly List<(string World, TextMeshProUGUI Items, TextMeshProUGUI Exploration)> areaRows = new();
    private ProgressTotals? shownTotals;
    private string? shownWorld;
    private bool filled;
    private readonly TextMeshProUGUI expandHint;
    private readonly List<(TextMeshProUGUI Label, ConfigEntry<UnityEngine.InputSystem.Key>? Key)> keyHints = new();
    private readonly List<(ConfigEntry<bool> Setting, Image Check, MarkerKind? Kind, TextMeshProUGUI? Here, TextMeshProUGUI? Game)> rows = new();
    private readonly TMP_FontAsset font;
    private readonly Sprite checkbox = null!;
    private readonly Sprite checkmark = null!;
    private readonly Action changed;

    internal FilterMenu(Transform owner, Action onChanged, MarkerIcons markerIcons)
    {
        changed = onChanged;
        icons = markerIcons;
        var template = ResourceManager.LoadAssetByRef<GameObject>(ResourceContext.Always,
            new AssetReference("17b199ad7998c5b4fb66a03f1d8c8a14"));
        font = ResourceManager.LoadAssetByRef<TMP_FontAsset>(ResourceContext.Always,
            new AssetReference("015129531cf17024cbbd13de5ca7e951"));
        if (!template || !font) throw new InvalidOperationException("Game menu artwork or font is unavailable.");
        foreach (var image in template.GetComponentsInChildren<Image>(true))
        {
            if (image.gameObject.name == "IconContainer" && image.transform.parent.name == "Checkbox") checkbox = image.sprite;
            if (image.gameObject.name == "Checkmark") checkmark = image.sprite;
        }
        if (!checkbox || !checkmark) throw new InvalidOperationException("Game checkbox artwork is unavailable.");

        root = new GameObject("Map Secrets filters");
        root.SetActive(false);
        root.transform.SetParent(owner, false);
        try
        {
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            root.AddComponent<GraphicRaycaster>();
            panel = Rect(root.transform, "Panel", 24, 62, Width, Height);
            panel.anchorMin = panel.anchorMax = new Vector2(0, 0);
            panel.pivot = new Vector2(0, 0);
            panel.anchoredPosition = new Vector2(24, 62);
            Image(panel, new Color(0.035f, 0.028f, 0.018f, 0.96f));
            // Fine gold rules echo the map's frame without obscuring more map area.
            Rule(panel, 0, 0, Width, 1);
            var left = Rule(panel, 0, 0, 1, Height);
            var right = Rule(panel, Width - 1, 0, 1, Height);
            right.anchorMin = new Vector2(1, 0); right.anchorMax = new Vector2(1, 1);
            right.offsetMin = new Vector2(-1, 0); right.offsetMax = Vector2.zero;
            left.anchorMin = new Vector2(0, 0); left.anchorMax = new Vector2(0, 1);
            left.offsetMin = Vector2.zero; left.offsetMax = new Vector2(1, 0);
            var bottom = Rule(panel, 0, 0, Width, 1);
            bottom.anchorMin = bottom.anchorMax = Vector2.zero;
            bottom.pivot = Vector2.zero; bottom.anchoredPosition = Vector2.zero;
            var header = Button(panel, "Filters", 10, 8, Width - 20, 38, () => Plugin.PanelExpanded.Value = !Plugin.PanelExpanded.Value);
            Text(header, Textos.Titulo, 12, 1, 300, 36, 27, Gold).characterSpacing = 2f;
            expandHint = Text(header, "", Width - 126, 5, 94, 28, 18, Gold);
            expandHint.enableAutoSizing = true;
            expandHint.fontSizeMin = 10;
            expandHint.alignment = TextAlignmentOptions.MidlineRight;
            gameTotal = Text(panel, "", 22, 48, Width - 44, 26, 20, Gold);
            areaTotal = Text(panel, "", 22, 74, Width - 44, 26, 20, Parchment);
            for (var i = 0; i < pages.Length; i++)
            {
                var index = i;
                pages[i] = Rect(panel, "Page " + i, 0, 0, Width, Height).gameObject;
                var tab = Button(panel, "Tab " + i, 14 + i * 108, 106, 108, 32, () => page = index);
                var label = Text(tab, Textos.Abas[i], 0, 0, 108, 32, 20, Gold);
                label.alignment = TextAlignmentOptions.Center; // Midline desalinha rótulos com acento.
                tabs.Add((label, i));
            }
            foreach (var i in new[] { 0, 1 })
            {
                Column(pages[i].transform, Textos.Aqui, 290, 140, 48, 16, Gold);
                Column(pages[i].transform, Textos.Jogo, 342, 140, 52, 16, Gold);
            }
            for (var i = 0; i < Categories.All.Length; i++)
            {
                var entry = Categories.All[i];
                var which = i < 10 ? 0 : 1;
                var key = entry.Kind switch { MarkerKind.Health => Hotkeys.Health, MarkerKind.Mana => Hotkeys.Mana,
                    MarkerKind.Secret => Hotkeys.Secrets, _ => null };
                Row(pages[which].transform, 164 + (which == 0 ? i : i - 10) * 34, Categories.Settings[entry.Kind], entry.Label, key, entry.Kind);
            }
            exploration = Text(pages[1].transform, "", 24, 384, Width - 48, 28, 19, Gold);
            untracked = Text(pages[1].transform, "", 24, 414, Width - 48, 28, 17, Parchment);
            Column(pages[2].transform, Textos.Abas[0], 240, 140, 90, 16, Gold);
            Column(pages[2].transform, Textos.Abas[1], 334, 140, 100, 16, Gold);
            var line = 0;
            foreach (var world in Plugin.Catalog.Areas.Where(a => Plugin.Catalog.Markers.Any(m => m.World == a)))
            {
                var y = 164 + line++ * 34;
                Text(pages[2].transform, Textos.Area(world), 24, y, 220, 32, 20, Parchment);
                areaRows.Add((world, Column(pages[2].transform, "", 240, y, 90, 19, Parchment), Column(pages[2].transform, "", 334, y, 100, 19, Parchment)));
            }
            foreach (var i in new[] { 1, 2 }) Text(pages[i].transform, Textos.Legenda, 24, 480, Width - 48, 28, 17, Parchment);
            var options = pages[3].transform;
            Row(options, 146, Plugin.Enabled, Textos.MostrarMarcadores, Hotkeys.Overlay);
            Row(options, 182, Plugin.HideCollected, Textos.EsconderColetados);
            Row(options, 218, Plugin.ShowUnexplored, Textos.SalasInexploradas);
            Row(options, 254, Plugin.Unverified, Textos.NaoVerificados);
            Row(options, 290, Plugin.RoomBell, Textos.Sino);
            Row(options, 326, Plugin.HoverLabels, Textos.Dicas);
            sizeLabel = Text(options, "", 24, 370, 300, 32, 21, Parchment);
            var smaller = Button(options, "Smaller markers", 344, 370, 40, 32, () => Plugin.IconSize.Value = Mathf.Max(12, Plugin.IconSize.Value - 4));
            Text(smaller, "-", 0, 0, 40, 32, 25, Gold).alignment = TextAlignmentOptions.Midline;
            var bigger = Button(options, "Larger markers", 394, 370, 40, 32, () => Plugin.IconSize.Value = Mathf.Min(80, Plugin.IconSize.Value + 4));
            Text(bigger, "+", 0, 0, 40, 32, 25, Gold).alignment = TextAlignmentOptions.Midline;
            Text(options, Textos.AvisoSino, 24, 410, Width - 48, 26, 18, Parchment);
            Text(options, Textos.AvisoNaoVerificados, 24, 440, Width - 48, 48, 17, Parchment).enableWordWrapping = true;
            for (var i = 0; i < pages.Length; i++)
            {
                Rule(pages[i].transform, 18, 516, Width - 36, 1);
                var reload = Button(pages[i].transform, "Reload", 14, 528, Width - 28, 32, () => { Plugin.Enabled.ConfigFile.Reload(); changed(); });
                Text(reload, Textos.Recarregar, 8, 0, Width - 44, 32, 20, Gold).alignment = TextAlignmentOptions.Midline;
            }
            Plugin.Logger.LogInfo("Map filters use the game's Latin font and settings checkbox artwork.");
        }
        catch { Object.Destroy(root); throw; }
    }

    internal void Refresh(bool visible, ProgressTotals? totals, string? world)
    {
        if (!root) return;
        root.SetActive(visible);
        if (!visible) return;
        var expanded = Plugin.PanelExpanded.Value;
        panel.sizeDelta = new Vector2(Width, expanded ? Height : Collapsed);
        for (var i = 0; i < pages.Length; i++) pages[i].SetActive(expanded && page == i);
        foreach (var tab in tabs)
        {
            tab.Label.transform.parent.gameObject.SetActive(expanded);
            tab.Label.color = tab.Index == page ? Gold : Parchment;
        }
        if (!filled || shownTotals != totals || shownWorld != world) Fill(totals, world);
        expandHint.text = (expanded ? "- " : "+ ") + Hotkeys.Label(Hotkeys.Menu);
        foreach (var hint in keyHints) hint.Label.text = Hotkeys.Label(hint.Key);
        sizeLabel.text = Textos.Tamanho(Plugin.IconSize.Value);
        foreach (var row in rows) row.Check.enabled = row.Setting.Value;
    }

    // Os números só mudam quando o progresso ou a área mudam; não remonta textos a cada quadro.
    private void Fill(ProgressTotals? totals, string? world)
    {
        filled = true; shownTotals = totals; shownWorld = world;
        var here = world == null ? null : totals;
        gameTotal.text = Textos.FaltamJogo + Textos.Summary(totals?.Collectibles);
        areaTotal.text = Textos.FaltamAqui + Textos.Summary(here?.CollectiblesIn(world!));
        exploration.text = Textos.FaltamJogo + Textos.Summary(totals?.Exploration);
        untracked.text = totals == null ? "" : Textos.SemRastreamento + totals.Untracked;
        foreach (var row in rows)
        {
            if (!row.Kind.HasValue) continue;
            row.Here!.text = Textos.Short(here?.ByKind(world!, row.Kind.Value));
            row.Game!.text = Textos.Short(totals?.ByKind(row.Kind.Value));
        }
        foreach (var row in areaRows)
        {
            row.Items.text = Pair(totals?.CollectiblesIn(row.World));
            row.Exploration.text = Pair(totals?.ExplorationIn(row.World));
            row.Items.color = row.Exploration.color = row.World == world ? Gold : Parchment;
        }
        static string Pair(Tally? tally) => tally is { Total: > 0 } t ? $"{Textos.Short(t)} de {t.Total}" : Textos.Short(tally);
    }

    private TextMeshProUGUI Column(Transform parent, string value, float x, float y, float width, float size, Color color)
    {
        var label = Text(parent, value, x, y, width, size < 18 ? 22 : 32, size, color);
        label.alignment = TextAlignmentOptions.MidlineRight;
        return label;
    }

    internal bool ContainsScreenPoint(Vector2 point) => root && root.activeInHierarchy
        && RectTransformUtility.RectangleContainsScreenPoint(panel, point, null);

    internal void Dispose() { if (root) Object.Destroy(root); }

    private void Row(Transform parent, float y, ConfigEntry<bool> setting, string label,
        ConfigEntry<UnityEngine.InputSystem.Key>? key = null, MarkerKind? kind = null)
    {
        var row = Button(parent, label, 12, y, Width - 24, 32, () => { setting.Value = !setting.Value; changed(); });
        var frame = Image(Rect(row, "Checkbox", 6, 2, 28, 28), Gold);
        frame.sprite = checkbox;
        frame.type = UnityEngine.UI.Image.Type.Sliced;
        frame.pixelsPerUnitMultiplier = 16f;
        var tick = Image(Rect(row, "Checkmark", 7, 3, 26, 26), Gold);
        tick.sprite = checkmark; tick.preserveAspect = true;
        if (kind.HasValue)
        {
            try
            {
                foreach (var sprite in icons.Get(kind.Value))
                {
                    var image = Image(Rect(row, "Category icon", 42, 0, 32, 32), Color.white);
                    image.sprite = sprite; image.preserveAspect = true;
                }
            }
            catch (Exception e) { Plugin.Logger.LogWarning($"Could not draw category icon: {e.Message}"); }
        }
        Text(row, label, kind.HasValue ? 84 : 46, 0, kind.HasValue ? 212 : 284, 32, 21, Parchment);
        TextMeshProUGUI? here = null, game = null;
        if (kind.HasValue)
        {
            here = Column(row, "", 278, 0, 48, 19, Parchment);
            game = Column(row, "", 330, 0, 52, 19, Parchment);
        }
        var hint = Text(row, "", 390, 2, 38, 28, 17, Gold);
        hint.alignment = TextAlignmentOptions.MidlineRight;
        hint.enableAutoSizing = true; hint.fontSizeMin = 8;
        keyHints.Add((hint, key));
        rows.Add((setting, tick, kind, here, game));
    }

    private RectTransform Button(Transform parent, string name, float x, float y, float width, float height, Action action)
    {
        var rect = Rect(parent, name, x, y, width, height);
        var background = Image(rect, Color.white);
        background.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        var colors = button.colors;
        colors.normalColor = new Color(Gold.r, Gold.g, Gold.b, 0f);
        colors.highlightedColor = new Color(Gold.r, Gold.g, Gold.b, 0.14f);
        colors.pressedColor = new Color(Gold.r, Gold.g, Gold.b, 0.26f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        var navigation = button.navigation; navigation.mode = Navigation.Mode.None; button.navigation = navigation;
        button.onClick.AddListener((UnityAction)action);
        return rect;
    }

    private TextMeshProUGUI Text(Transform parent, string value, float x, float y, float width, float height, float size, Color color)
    {
        var label = Rect(parent, "Text", x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSharedMaterial = font.material;
        label.fontSize = size;
        label.color = color;
        label.text = value;
        label.richText = false;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Ellipsis;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.raycastTarget = false;
        return label;
    }

    private static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
    {
        var go = new GameObject(name);
        var rect = go.AddComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    private static Image Image(RectTransform rect, Color color)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color; image.raycastTarget = false;
        return image;
    }

    private static RectTransform Rule(Transform parent, float x, float y, float width, float height)
    {
        var rect = Rect(parent, "Gold rule", x, y, width, height);
        Image(rect, new Color(Gold.r, Gold.g, Gold.b, 0.5f));
        return rect;
    }
}
