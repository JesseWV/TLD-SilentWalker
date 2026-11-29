using ModSettings;
using System.Reflection;

namespace SilentWalker
{
    public class Settings : JsonModSettings
    {
        internal static readonly bool DebugLogging = false;

        internal const int ModeLinked = 0;
        internal const int ModeSeparate = 1;

        internal static Settings Instance { get; } = new();

        internal static void OnLoad()
        {
            MigrateFromV1();
            MigrateFrom2_0();
            Instance.AddToModSettings(Core.DisplayName);
            Instance.ApplyVisibility();
        }

        private static void MigrateFromV1()
        {
            try
            {
                string path = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, Core.Name + ".json");
                if (!File.Exists(path))
                {
                    return;
                }

                string json = File.ReadAllText(path);
                string? summary = ApplyV1(json);
                if (summary != null)
                {
                    Instance.Save();
                    Core.Logger.Msg($"settings from v1.0.0 translated: {summary}");
                }
            }
            catch (Exception e)
            {
                Core.Logger.Warning($"could not translate v1.0.0 settings, using defaults: {e.Message}");
            }
        }

        private static void MigrateFrom2_0()
        {
            try
            {
                string path = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, Core.Name + ".json");
                if (!File.Exists(path) || Read2_0Switch(File.ReadAllText(path)) is not bool wasOn)
                {
                    return;
                }

                Instance.experimental = wasOn;
                if (!wasOn)
                {
                    Instance.groundVolumePercent = 100;
                    Instance.clothingVolumePercent = 100;
                }

                Instance.Save();
                Core.Logger.Msg(wasOn
                    ? $"settings from 2.0.0 converted: Fine tuning was on, Boots {Instance.groundVolumePercent}% and Clothing {Instance.clothingVolumePercent}% kept, Experimental on"
                    : "settings from 2.0.0 converted: Fine tuning was off, Boots and Clothing at 100% as they were in effect, Experimental off");
            }
            catch (Exception e)
            {
                Core.Logger.Warning($"could not convert 2.0.0 settings, keeping them as loaded: {e.Message}");
            }
        }

        internal static bool? Read2_0Switch(string json)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(json, "\"experimental\"\\s*:"))
            {
                return null;
            }

            var m = System.Text.RegularExpressions.Regex.Match(json, "\"showDetailed\"\\s*:\\s*(true|false)");
            return m.Success ? m.Groups[1].Value == "true" : null;
        }

        internal static string? ApplyV1(string json)
        {
            var silence = System.Text.RegularExpressions.Regex.Match(json, "\"silenceFootSteps\"\\s*:\\s*(true|false)");
            int? V1(string material)
            {
                var m = System.Text.RegularExpressions.Regex.Match(json, $"\"inventoryWeight{material}Volume\"\\s*:\\s*(\\d+)");
                return m.Success ? int.Parse(m.Groups[1].Value) : null;
            }

            int? general = V1("General"), wood = V1("Wood"), metal = V1("Metal"), water = V1("Water");
            if (!silence.Success && general == null && wood == null && metal == null && water == null)
            {
                return null;
            }

            if (silence.Success && silence.Groups[1].Value == "true")
            {

                Instance.mode = ModeLinked;
                Instance.movementNoisePercent = 0;
                return "Silence Foot Steps on -> Wildlife hears: What you hear, Overall footstep noise 0%";
            }

            Instance.packGeneralNoisePercent = NoiseFor(general);
            Instance.packWoodNoisePercent = NoiseFor(wood);
            Instance.packMetalNoisePercent = NoiseFor(metal);
            Instance.packWaterNoisePercent = NoiseFor(water);
            bool any = Instance.packGeneralNoisePercent < 100 || Instance.packWoodNoisePercent < 100 || Instance.packMetalNoisePercent < 100 || Instance.packWaterNoisePercent < 100;
            if (any)
            {
                Instance.mode = ModeSeparate;
            }

            return any
                ? $"Wildlife hears: Set separately, Small supplies {Instance.packGeneralNoisePercent}%, Wood {Instance.packWoodNoisePercent}%, Metal {Instance.packMetalNoisePercent}%, Water {Instance.packWaterNoisePercent}%"
                : "all v1 settings were vanilla, nothing to change";
        }

        internal static int NoiseFor(int? v1Percent)
        {
            if (v1Percent is not int p || p >= 100)
            {
                return 100;
            }

            if (p <= 0)
            {
                return 0;
            }

            double db = -20.0 * Math.Log10(p / 100.0);
            return (int)Math.Max(0, 100 - Math.Round(db / 0.3));
        }

        protected override void OnChange(FieldInfo field, object? oldValue, object? newValue)
        {
            base.OnChange(field, oldValue, newValue);
            ApplyVisibility();
            ApplyEnabled();
        }

        private void ApplyEnabled()
        {
            if (enabled)
            {
                FootstepEmitter.ApplyGain();
            }
            else
            {
                FootstepEmitter.Remove();
            }
        }

        protected override void OnConfirm()
        {
            base.OnConfirm();
            ApplyEnabled();
        }

        private void ApplyVisibility()
        {
            bool on = enabled;
            bool separate = mode == ModeSeparate;
            SetFieldVisible(nameof(mode), on);
            SetFieldVisible(nameof(movementNoisePercent), on && !separate);
            SetFieldVisible(nameof(hearingPercent), on && separate);
            SetFieldVisible(nameof(footstepVolumePercent), on && separate);
            SetFieldVisible(nameof(packGeneralNoisePercent), on);
            SetFieldVisible(nameof(packWoodNoisePercent), on);
            SetFieldVisible(nameof(packMetalNoisePercent), on);
            SetFieldVisible(nameof(packWaterNoisePercent), on);
            SetFieldVisible(nameof(groundVolumePercent), on);
            SetFieldVisible(nameof(clothingVolumePercent), on);
            SetFieldVisible(nameof(experimental), on);
            SetFieldVisible(nameof(packTreblePercent), on && experimental);
            SetFieldVisible(nameof(metalRingPercent), on && experimental);
            RefreshGUI();
        }

        [Section("Silent Walker")]
        [Name("Enabled")]
        [Description("Off: the mod does nothing at all. Footsteps, wildlife hearing and everything else are vanilla until you turn it back on.")]
        public bool enabled = true;

        [Section("Footsteps")]
        [Name("Wildlife hears")]
        [Description("What you hear: every slider on this page changes your footstep sound and, by the same amount, how far animals hear you.\n" +
            "Set separately: the sliders change only the sound, and one slider of its own sets how far animals hear you.")]
        [Choice("What you hear", "Set separately")]
        public int mode = ModeLinked;

        [Name("Overall footstep noise")]
        [Description("Your whole footstep: boots, clothing and pack together. You hear it at this % volume, and animals hear it at this % of their normal distance.\n" +
            "Multiplies with every slider under Your gear: 50% here and 50% Clothing rustle gives clothing at 25%. 100% is vanilla. Crouching and walking still reduce hearing further.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int movementNoisePercent = 100;

        [Name("Footstep volume (sound only)")]
        [Description("How loud you hear your whole footstep. Never changes what animals hear.\n" +
            "Multiplies with every slider under Your gear: 50% here and 50% Clothing rustle gives clothing at 25%. 100% is vanilla, relative to the game's sound effects volume.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int footstepVolumePercent = 100;

        [Name("Wildlife hearing (gameplay only)")]
        [Description("How far animals can hear your footsteps, as a % of their normal distance. Never changes what you hear, and the sliders below do not change it.\n" +
            "100% is vanilla. Crouching and walking still reduce it further.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int hearingPercent = 100;

        [Section("Your gear")]
        [Name("Boots on the ground")]
        [Description("Volume of your boots on the ground, as a % of vanilla, multiplied by the overall footstep slider: 50% here and 50% there gives 25%.\n" +
            "When wildlife hears what you hear, animals hear the difference too, in proportion to how much of your noise the boots make.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int groundVolumePercent = 100;

        [Name("Clothing rustle")]
        [Description("Volume of your clothing as you move, as a % of vanilla, multiplied by the overall footstep slider: 50% here and 50% there gives 25%.\n" +
            "When wildlife hears what you hear, animals hear the difference too, in proportion to how much of your noise the clothing makes.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int clothingVolumePercent = 100;

        [Name("Pack - Supplies")]
        [Description("Matches, medicine, bandages, sewing kit, paper. Lower values model packing them carefully: 90% leaves about 70% of the volume, 50% about 18%, 0% is silent.\n" +
            PackNote)]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int packGeneralNoisePercent = 100;

        [Name("Pack - Wood")]
        [Description("Firewood and sticks. Lower values model tying them down: 90% leaves about 70% of the volume, 50% about 18%, 0% is silent.\n" +
            PackNote)]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int packWoodNoisePercent = 100;

        [Name("Pack - Metal")]
        [Description("Tools, scrap, cans and canned drinks. Lower values model wrapping and separating them: 90% leaves about 70% of the volume, 50% about 18%, 0% is silent.\n" +
            PackNote)]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int packMetalNoisePercent = 100;

        [Name("Pack - Water")]
        [Description("Water, lamp fuel, antiseptic and other bottles. Lower values model wedging them upright: 90% leaves about 70% of the volume, 50% about 18%, 0% is silent.\n" +
            PackNote)]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int packWaterNoisePercent = 100;

        [Section("Experimental")]
        [Name("Tone controls")]
        [Description("On: the two tone sliders below take effect. Off: they are hidden and ignored, and your pack's tone stays vanilla.\n" +
            "Not yet tuned by ear; feedback welcome.")]
        public bool experimental = false;

        [Name("Pack treble (tone only)")]
        [Description("The high frequencies of everything in your pack. 100% is vanilla; lower values muffle the pack, as if it were wrapped in fabric.\n" +
            "Changes the tone you hear, never wildlife hearing, whatever Wildlife hears is set to.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int packTreblePercent = 100;

        [Name("Metal ring (tone only)")]
        [Description("The ring of metal in your pack. 100% is vanilla; lower values take the ring out, as if each piece were wrapped.\n" +
            "Changes the tone you hear, never wildlife hearing, whatever Wildlife hears is set to.")]
        [Slider(0, 100, NumberFormat = "{0:0}%")]
        public int metalRingPercent = 100;

        private const string PackNote = "Applies only to this gear while you carry it, and matters more the more you carry. Multiplied by the overall footstep slider: 50% there and 50% here gives about 9%. " +
            "When wildlife hears what you hear, animals hear the difference too.";
    }
}
