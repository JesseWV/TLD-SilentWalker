# SilentWalker

Allows you to simulate packing your backpack like a seasoned survivor. Think of it as everything packed thoughtfully and deliberately. Bottles completely full and upright, metal separated and wrapped, firewood tied. The mod makes your movement quieter for you, the wildlife, or both.

## What it does

One slider, **Overall footstep noise**, makes your whole footstep quieter, for you and for the wildlife alike.

Below it, sliders for your boots, your clothing and each kind of gear in your pack let you quiet each part of the footstep. Each of them works on top of the overall slider.

By default the wildlife hears exactly what you hear. If you want the sound without the gameplay change, or the reverse, set **Wildlife hears** to *Set separately*. Every setting is described under [Settings](#settings) below.

## Requirements

- The Long Dark 2.55 or later (tested on 2.60)
- MelonLoader 0.7.2 or later
- ModSettings

## Settings

Open the game's Mod Settings menu and choose SilentWalker. The settings are listed in the order they appear there. On every slider, 100% is vanilla.

| Setting | Description |
| --- | --- |
| **Enabled** | Off: the mod does nothing at all, and footsteps, wildlife hearing and everything else are vanilla until you turn it back on. The other settings are hidden while it is off. (Default: on) |
| ***Footsteps*** | |
| Wildlife hears | *What you hear*: every slider changes your footstep sound and, by the same amount, how far animals hear you. *Set separately*: the sliders change only the sound, and a slider of its own sets how far animals hear you. (Default: What you hear) |
| Overall footstep noise | Shown with *What you hear*. Your whole footstep: you hear it at this percentage of its volume, and animals hear it at this percentage of their normal distance. Crouching and walking still reduce hearing further. (Default: 100%) |
| Footstep volume (sound only) | Shown with *Set separately*. How loud you hear your whole footstep, relative to the game's sound effects volume. Never changes what animals hear. (Default: 100%) |
| Wildlife hearing (gameplay only) | Shown with *Set separately*. How far animals can hear your footsteps, as a percentage of their normal distance. Never changes what you hear. Crouching and walking still reduce it further. (Default: 100%) |
| ***Your gear*** | Every slider here multiplies with the overall slider (Overall footstep noise, or Footstep volume): 50% there and 50% Clothing rustle gives clothing at 25%. With *What you hear*, animals hear the difference too, in proportion to how much of your noise that part makes, so quieting gear you carry little of changes little. |
| Boots on the ground | Volume of your boots on the ground. (Default: 100%) |
| Clothing rustle | Volume of your clothing as you move. (Default: 100%) |
| Pack - Supplies | Matches, medicine, bandages, sewing kit, paper. The four pack sliders apply only to gear you carry, and matter more the more you carry: 90% leaves about 70% of the volume, 50% about 18%, 0% is silent, so 50% overall and 50% on a pack slider gives about 9%. (Default: 100%) |
| Pack - Wood | Firewood and sticks. (Default: 100%) |
| Pack - Metal | Tools, scrap, cans and canned drinks. (Default: 100%) |
| Pack - Water | Water, lamp fuel, antiseptic and other bottles. (Default: 100%) |
| ***Experimental*** | |
| Tone controls | On: the two tone sliders below take effect. Off: they are hidden and ignored, and your pack's tone stays vanilla. (Default: off) |
| Pack treble (tone only) | The high frequencies of everything in your pack. Lower values muffle the pack, as if it were wrapped in fabric. Never changes wildlife hearing. (Default: 100%) |
| Metal ring (tone only) | The ring of metal in your pack. Lower values take the ring out, as if each piece were wrapped. Never changes wildlife hearing. (Default: 100%) |

Settings saved by 2.0.0 keep their effect. The one change is Show detailed settings, which used to hide and switch off the boots, clothing and tone sliders: boots and clothing now always apply, and the switch, now Tone controls, covers only the tone sliders. On the first launch your old switch is carried over, and if it was off, boots and clothing are set to 100%, which is what they were doing while hidden.

## Upgrading from 1.0.0

Your 1.0.0 settings are translated on the first launch. If footsteps were silenced, Overall footstep noise is set to 0%. If you had lowered any of the backpack sliders, Wildlife hears is set to *Set separately* (which, like 1.0.0, changes only the sound) and the matching gear sliders are set to the same loudness. The defaults of 2.0.0 are otherwise vanilla: open the mod's page in Mod Settings to set it up.

## Game updates

After a game update that changes the footstep sounds, the boots, clothing, gear and tone sliders may stop working until SilentWalker is updated. The overall slider and *Set separately* keep working, and your footsteps always play.

## Known limits

- How much each kind of gear adds to what wildlife hears is a first estimate. Feedback is welcome.
- Mods that replace or block the game's footsteps may not work with SilentWalker.
