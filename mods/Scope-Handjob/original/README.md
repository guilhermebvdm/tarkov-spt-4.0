# Scope Handjob

**No more remote-control scopes.** In vanilla Tarkov the magnification, reticle or mode of a scope changes by itself, as if by remote control. With this mod your character's **left hand** reaches up to the scope and works it first: turns the zoom knob, throws the lever, presses the button or flips the magnifier. Then the hand goes back to the handguard.

A BepInEx client mod for **SPT 4.1.6**.

## Showcase

**Zoom key on a variable scope (EOTech Vudu):** one quick twist from 1x to 6x. The picture zooms in smoothly instead of jumping like vanilla.

![Vudu zoom key](vudu-zoom-key.gif)

**Mouse wheel (EOTech Vudu):** zoom in and out step by step. The left hand is on the knob for every turn.

![Vudu mouse wheel](vudu-mouse-wheel.gif)

**Thermal scope buttons (FLIR RS-32):** the hand presses the button on top of the scope to change zoom.

![FLIR RS-32 buttons](flir-rs32-buttons.gif)

**Flip magnifier (EOTech HHS-1):** the hand flips the 3x magnifier up and down, both while aiming and from the hip.

![HHS-1 magnifier flip](hhs1-flip.gif)

**Flip-up cover (Aimpoint CS):** finger flips the cover up and down, both while aiming and from the hip.

![Aimpoint CS cover flip](aimpoint-cs-flipcover.gif)

**Lever Scopes (ELCAN Specter DR):** finger pushes and pulls the lever back and forth, picture inside now goes dark and blurry for a moment mid-throw.

![ELCAN Specter DR lever](specterdr-lever.gif)

**Some Other Animations:**

![BOSS XE knob](bossxe-knob.gif)
![ECHO1 front button](echo1-front.gif)
![EKP1S03 knob](ekp1s03-knob.gif)


## What it does

- **Mouse wheel zoom** on variable scopes: the hand takes hold of the zoom ring and turns its whole range in one wrist turn, so there is no letting go while you scroll. It lets go after a few seconds without zooming (**Let Go After No Zoom**), when you stop aiming, when you fire, or when you double tap the **Release Hand From Ring Key**. With **Hardcore Mode** on, the ring turns as far as the real one: the hand lets go at the end of its wrist turn and grips again (during a pause, and faster while you keep scrolling).
- **Zoom / mode key** :
  - Variable scopes: one quick twist from lowest to highest magnification, or back. With **Hardcore Mode** on, the hand turns the ring stroke by stroke, only quickly and by itself.
  - Lever scopes (ELCAN Specter DR, Valday PS-320): the hand throws the lever, and the picture through the scope goes dark for a moment mid-throw.
  - EOTech HHS-1 and magnifier combos: the hand flips the magnifier over, and the magnifier moves with the hand.
  - Aimpoint CS ([WTT - Armory](https://github.com/WelcomeToThursday/WTT-Armory/tree/4.0)): the thumb flicks the rear lens cover open, and the index finger flicks it shut again.
  - Sights with buttons (thermals, red dots, reticle or palette changes): the hand presses the button, or turns the knob on SUSAT, MARS and Tasco ProPoint.
- **Thermal / night vision screens** keep their picture when you are not aiming, like a real powered sight (can be turned off, with its own frame rate limit).
- **Waits for the hand:** the change happens when the hand gets there, not before.
- **Stays clear of the gun:** between the handguard and the scope the hand goes round the side of the gun, not through it, and on the way back it first turns back from the knob twist, lever throw or magnifier flip.
- **The left hand waits its turn:** while you reload, check the magazine, chamber or fire mode, or open a door, a zoom change waits until the hand is free (it is dropped after 2 seconds, never done without the hand). Other mods that use the same shared left-hand queue take turns with it.
- **Reload, checks and doors wait for the hand:** while the hand is on the scope, a reload, a magazine or chamber check, a door, a switch or looting first sends the hand back to the handguard at your Return Time, then the action starts.
- **Fast presses:** the mode key counts at most 4 presses a second. Every press that counts gets its own hand movement.
- **Sights with nothing to switch:** pressing the mode key on a sight with only one mode does nothing at all, with no press animation and no gun wobble.
- **Canted sights** (on a 45° mount): while you aim through the canted sight, the mode key works on the canted sight only. While you are not aiming, it works on the main scope.
- **Gun shake:** the gun gives a small jolt when the hand leaves the handguard, works the scope, and comes back.
- **[Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul) (Realism) support:** in Short Stock while not aiming, the gun is lowered first, the zoom changes, the hand lets go as soon as you stop scrolling, then Short Stock comes back. In the pistol Patrol stance, the hand reaches from where [Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul) holds it, and the zoom / mode key works there too. [Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul) is optional.
- **Fika:** teammates see your scope change when your hand makes it, not at the key press.
- **[PiP Disabler](https://github.com/Fiodorwellfme/PiP-Disabler):** while [PiP Disabler](https://github.com/Fiodorwellfme/PiP-Disabler) is installed and switched on, this mod stands aside and the game changes zoom the vanilla way.

Only your own character's hand moves. Other players and bots are not changed.

## Requirements

- SPT 4.1.6. BepInEx comes with SPT.
- Only [WTT - ContentBackport](https://github.com/WelcomeToThursday/WTT-Backport) and its dependencies are required. [Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul), [WTT - Armory](https://github.com/WelcomeToThursday/WTT-Armory/tree/4.0), [Eco's Attachment Emporium](https://sp-mod.com/mod/2882/ecos-attachment-emporium), [Epic's All In One](https://github.com/EpicRangeTime/EpicRangeTime-Weapons), [Eukyre's Consortium of Things](https://github.com/eukyre/Eukyre-Consortium) and [ISB-Aishi](https://github.com/Sam-C-137/ISB-Aishi) are optional.

## Install

1. Close the game.
2. Unzip into your SPT folder, the one that has `EscapeFromTarkov.exe` in it.
3. You should now have `BepInEx/plugins/ScopeHandjob/ScopeHandjob.dll`.

To uninstall, delete the `BepInEx/plugins/ScopeHandjob` folder.

## Settings (F12)

| Section | Setting | What it does |
|---|---|---|
| 1. General | Enabled | Off = vanilla instant changes. |
| | Wait For Hand | On = the change waits for the hand. Off = instant change, and the hand only moves for looks. |
| | Release Hand From Ring Key (Double Tap) | Double tap it to take the hand off the zoom ring now instead of waiting for Let Go After No Zoom. Default Left Alt; None = off. |
| | Ignore Mode Key When Nothing Changes | On = the mode key does nothing on one-mode sights. |
| | Mouse Wheel Zoom Only While Aiming | On = the mouse wheel changes magnification only while you aim down sights; from the hip the hand stays put. Handy if another mod uses the wheel too, such as [Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul)'s Alt + mouse wheel. Off by default. |
| | Zoom / Mode Key Only While Aiming | On = the zoom / mode key works only while you aim down sights. Off by default. |
| | Lever Scope Picture: Darken / Blur | How dark and blurry the picture through a lever scope gets mid-throw. 0 = off. |
| | Thermal / Night Vision Screen When Not Aiming | On = screen scopes keep their picture when you are not aiming. Off = vanilla. On by default. |
| | Thermal / Night Vision Screen FPS When Not Aiming | 10 to 90, default 30: how often that picture is redrawn while not aiming. Lower = more frame rate saved. Aiming is never limited. |
| 2. Timing | Reach / Return Time | How fast the hand goes to the scope and back. Default 0.5 s. |
| | Let Go After No Zoom | Seconds without zooming before the hand lets go of the zoom ring. Default 3 s, 0.2 to 10. |
| | Switch Time | How long one lever throw, button press or magnifier flip takes. |
| | Regrip Time | How long a regrip on the zoom ring takes (Hardcore Mode). Default 0.4 s. |
| | Fast Twist Time | How long the mode key's quick twist on a variable scope takes (Hardcore Mode: each stroke). |
| | Lens Cover Speed | How fast the finger flicks a lens cover open or shut (Aimpoint CS). The hand's trip there and back is not affected. |
| 3. [Stance Overhaul](https://github.com/space-commits/spt-stance-overhaul) | Short Stock: Lower To Change Zoom | On = lower the gun to change zoom in Short Stock. Off = no zoom change in Short Stock while not aiming. |
| 4. Gun Shake | Shake When Hand Moves (Mouse Wheel) / Shake When Hand Presses (Mode Key) / Shake Strength | Turn the jolts on or off and set how strong they are. |
| 5. Hardcore Immersion | Hardcore Mode | Off = the hand turns the zoom ring's whole range in one wrist turn. On = the ring turns as far as the real one: the hand regrips with the mouse wheel and the zoom key turns it stroke by stroke. Off by default. |

## Supported scopes

Each scope has a hand animation made by hand in game. Scopes not on this list change the vanilla way, with no hand.

**Variable zoom or zoom modes:** Armasight Zeus-Pro 640 · Burris FullField TAC30 1-4x24 · DEON March-F 1-8x24 ([WTT - ContentBackport](https://github.com/WelcomeToThursday/WTT-Backport)) · ELCAN Specter DR 1x/4x (black and FDE) · EOTech HHS-1 (black and tan) · EOTech Vudu 1-6x24 · FLIR RS-32 · Hensoldt FF 4-16x56 · KMZ 1P59 3-10x · KMZ 1P69 3-10x · Leupold Mark 4 LR 6.5-20x50 · Leupold Mark 4 MR/T 2.5-8x36 ([WTT - ContentBackport](https://github.com/WelcomeToThursday/WTT-Backport)) · Leupold Mark 5HD 5-25x56 · March Tactical 3-24x42 · NcSTAR ADO P4 3-9x42 · Nightforce ATACR 7-35x56 · SIG Sauer ECHO1 · SIG Sauer TANGO6T 1-6x24 · Schmidt & Bender PM II 1-8x24, 3-20x50 and 5-25x56 · Valday PS-320 · Vortex Razor HD Gen.2 1-6x24 · Vortex Viper HS 2.5-10x ([Eco's Attachment Emporium](https://sp-mod.com/mod/2882/ecos-attachment-emporium))

**Lens cover:** Aimpoint CS ([WTT - Armory](https://github.com/WelcomeToThursday/WTT-Armory/tree/4.0); its mode key flips the rear lens cover open and shut)

**Reticle, brightness, laser or palette modes:** Axion Kobra EKP-1S-03, EKP-8-02 and EKP-8-18 · BAE SUSAT 4x32 ([WTT - Armory](https://github.com/WelcomeToThursday/WTT-Armory/tree/4.0)) · BelOMO PK-06 · BelOMO PSO-1, PSO-1M2 and PSO-1M2-1 · Holosun HS401G5 · ITL MARS ([WTT - Armory](https://github.com/WelcomeToThursday/WTT-Armory/tree/4.0); its mode turns the IR laser on and off, which you can only see with night vision) · Leapers UTG · Monstrum Compact 2x32 · Monstrum Marksman 3x30 ([WTT - ContentBackport](https://github.com/WelcomeToThursday/WTT-Backport)) · Trijicon REAP-IR · VOMZ Pilad P1x42 · Walther MRS · Wilcox BOSS Xe

**[Epic's All In One](https://github.com/EpicRangeTime/EpicRangeTime-Weapons):** Burris RT-6 1-6x24 · ELCAN SpecterDR 1.5x/6x · Kahles K624i 6-24x56 · Leupold Mark 5HD 3.6-18x44 (black and FDE) and 5-25x56 (Mil-FDE) · Leupold Mark 8 CQBSS 1.1-8x28 · Nightforce ATACR F1 1-8x24, 4-16x42 and 4-20x50 · Nightforce NXS 3.5-15x50 · Steiner R1X · Trijicon Accupower 1-8x28 · Vortex "Eleanor" AMG 1-10x24 (black and FDE) · Vortex Golden Eagle HD 15-60x52 · magnifier combos: EOTech EXPS3, Leupold LCO, SIG ROMEO8T and Vortex UH-1 with G33 or Unity FTC, Aimpoint T-1 with Unity FTC

**[Eukyre's Consortium of Things](https://github.com/eukyre/Eukyre-Consortium):** EOTech EXPS3-1 · Holosun HE509T X2 (black and FDE) · SIG BRAVO5 5x30 · SIG ROMEO9T (black and FDE) · Tasco ProPoint 1x42 · Trijicon RMR HD · Vortex M157 1-8x30

**[ISB-Aishi](https://github.com/Sam-C-137/ISB-Aishi):** ELCAN Specter DR 1x/4x (tan) · EOTech Vudu 1-6x24 (FDE) · Schmidt & Bender PM II 1-8x24, 3-20x50 and 5-25x56 (black) · SIG TANGO6T 1-6x24 (black) · Vortex Razor HD Gen.2 1-6x24 (black, FDE, and the one on the Radian Model 1 (Aishi))

## Known limitations

- **Left hand only.**
- The animations were made with **[WTT - ContentBackport](https://github.com/WelcomeToThursday/WTT-Backport)** installed. That mod replaces the models of several scopes, for example the HHS-1, Vudu, Specter DR and some thermals. Without it, some of those scopes may have no hand, or the hand may not sit exactly on the part.
- Incompatible with [PiP Disabler](https://github.com/Fiodorwellfme/PiP-Disabler).
- Fingers might still clip through guns / scopes.
- With Fika, teammates do not see your hand move; they only see the scope change.
- [Epic](https://github.com/EpicRangeTime/EpicRangeTime-Weapons)'s ROMEO9t switches red / green with the change-sight key (it is two sights), so it gets no hand.

## Reporting a problem

Please open an issue and include:

- which scope and which gun,
- what you did (mouse wheel or mode key, aiming or not),
- your `BepInEx/LogOutput.log`.

## Disclaimer

This mod's code and the in-game posing tools were built with the help of AI. The hand animations themselves were made by hand: every pose was set and tuned in game manually, using those AI-built tools.
