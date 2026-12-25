using BepInEx.Configuration;
using UnityEngine.InputSystem;

namespace MapAssist;

internal static class Hotkeys
{
    internal static ConfigEntry<Key> Menu = null!, Overlay = null!, Health = null!, Mana = null!, Secrets = null!;
    internal static void Bind(ConfigFile config)
    {
        Menu = BindKey("Menu", Key.F4, "Abrir ou recolher o painel");
        Overlay = BindKey("Overlay", Key.F6, "Ligar ou desligar todos os marcadores");
        Health = BindKey("Health", Key.F7, "Corações de vida");
        Mana = BindKey("Mana", Key.F8, "Corações de magia");
        Secrets = BindKey("Secrets", Key.F10, "Passagens secretas");
        ConfigEntry<Key> BindKey(string name, Key fallback, string description) => config.Bind("Hotkeys", name, fallback,
            description + " com o mapa da área aberto. None desativa o atalho.");
    }

    internal static bool Pressed(Keyboard keyboard, ConfigEntry<Key> setting)
        => setting.Value != Key.None && Enum.IsDefined(typeof(Key), setting.Value) && keyboard[setting.Value].wasPressedThisFrame;

    internal static string Label(ConfigEntry<Key>? setting) => setting == null || setting.Value == Key.None ? "" : setting.Value.ToString();
}
