using System;
using BoneLib.BoneMenu;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(KorsensOverkill.Main), "Korsen's Overkill", "0.1.0", "Korsen")]
[assembly: MelonGame("Stress Level Zero", "BONELAB")]

namespace KorsensOverkill
{
    /// <summary>
    /// First project foundation. Menu toggles are currently UI/state placeholders;
    /// gameplay effects, wrist rendering, content indexing, and Fusion networking
    /// are separate implementation stages.
    /// </summary>
    public class Main : MelonMod
    {
        private static readonly Color Purple = new Color(0.67f, 0.36f, 1.0f, 1.0f);
        private static readonly Color PalePurple = new Color(0.82f, 0.68f, 1.0f, 1.0f);

        private static Page _root;
        private static Page _movement;
        private static Page _elements;
        private static Page _reality;
        private static Page _physical;
        private static Page _search;
        private static Page _settings;

        private static bool _flight;
        private static bool _superSpeed;
        private static bool _superJump;
        private static bool _zeroGravity;
        private static bool _fireVisuals;
        private static bool _iceVisuals;
        private static bool _lightningVisuals;
        private static bool _telekinesis;
        private static bool _timeSlow;
        private static bool _invisibility;
        private static bool _enhancedStrength;
        private static bool _regeneration;

        private static string _searchText = "";

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("KORSEN'S OVERKILL: initializing project foundation...");
            BuildBoneMenu();
            LoggerInstance.Msg("KORSEN'S OVERKILL: BoneMenu pages created.");
            LoggerInstance.Warning("Wrist hologram, gameplay effects, mod catalog search, and Fusion sync are not implemented in this starter build.");
        }

        private void BuildBoneMenu()
        {
            _root = Page.Root.CreatePage("Korsen's Overkill", Purple, maxElements: 8);
            // Child pages are navigated through BoneMenu's page navigation.
            _root.CreateFunction("Project status: starter build", PalePurple, () =>
                LoggerInstance.Msg("Korsen's Overkill starter build is loaded."));

            _movement = _root.CreatePage("Movement", Purple);
            AddToggle(_movement, "Flight", false, v => _flight = v);
            AddToggle(_movement, "Super Speed", false, v => _superSpeed = v);
            AddToggle(_movement, "Super Jump", false, v => _superJump = v);
            AddToggle(_movement, "Zero Gravity", false, v => _zeroGravity = v);

            _elements = _root.CreatePage("Elemental", Purple);
            AddToggle(_elements, "Fire Visuals", false, v => _fireVisuals = v);
            AddToggle(_elements, "Ice Visuals", false, v => _iceVisuals = v);
            AddToggle(_elements, "Lightning Visuals", false, v => _lightningVisuals = v);

            _reality = _root.CreatePage("Reality", Purple);
            AddToggle(_reality, "Telekinesis", false, v => _telekinesis = v);
            AddToggle(_reality, "Time Slow (local prototype)", false, v => _timeSlow = v);
            AddToggle(_reality, "Invisibility", false, v => _invisibility = v);

            _physical = _root.CreatePage("Physical", Purple);
            AddToggle(_physical, "Enhanced Strength", false, v => _enhancedStrength = v);
            AddToggle(_physical, "Regeneration", false, v => _regeneration = v);

            _search = _root.CreatePage("Mod Search", Purple);
            _search.CreateString("Search text", PalePurple, _searchText, value =>
            {
                _searchText = value ?? "";
                LoggerInstance.Msg("Search query entered: " + _searchText);
            });
            _search.CreateFunction("Search (coming soon)", PalePurple, () =>
            {
                LoggerInstance.Warning("Catalog search is not connected yet. SpawnLab already searches base-game and downloaded spawnables.");
            });
            _search.CreateFunction("SpawnLab info", PalePurple, () =>
            {
                LoggerInstance.Msg("SpawnLab is an optional companion mod. This starter does not call its internal API.");
            });

            _settings = _root.CreatePage("Settings", Purple);
            _settings.CreateFunction("Startup branding: KORSENS OVERKILL", PalePurple, () =>
                LoggerInstance.Msg("KORSENS OVERKILL - purple intro animation is planned for the wrist UI stage."));
            _settings.CreateFunction("Fusion status: not connected", PalePurple, () =>
                LoggerInstance.Warning("Fusion module integration has not been implemented or tested yet."));
        }

        private static void AddToggle(Page page, string label, bool initial, Action<bool> setter)
        {
            page.CreateBool(label, PalePurple, initial, value =>
            {
                setter(value);
                // These values only store the requested state in this starter project.
                // They do not change player physics or affect other players yet.
                LoggerInstance.Msg(label + ": " + (value ? "ON" : "OFF") + " (prototype toggle)");
            });
        }
    }
}
