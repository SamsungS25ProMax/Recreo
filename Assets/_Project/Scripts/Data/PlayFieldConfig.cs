using UnityEngine;

namespace Recreo.Data
{
    /// D88 (2 Dec 2026): the two looks of the label printed on each 3D bin's front (PlayFieldConfig → Bin Label Style).
    public enum BinLabelStyle
    {
        /// A paper sticker tinted toward the bin's colour, taped on, drawn by hand (BinLabel_<NAME>.png, the model's own).
        MarkerSticker,
        /// Sprayed through a stencil straight onto the bin, in the bin's deep colour (BinLabel_<NAME>_Stencil.png).
        StencilSpray,
    }

    /// The play field's look and feel in one asset (the developer's "sandbox", 30 Oct 2026): how big the items are and
    /// how far apart they appear, the timer outline and its colours, the 3D items and bins, the lids, and a few
    /// timings. Everything here is read while the game runs, so a change made in the Inspector during Play Mode shows at
    /// once or on the next item, and it is kept when Play stops (this is an asset, not a scene object). How long items
    /// last is a game rule and stays in each LevelData and in ChallengeConfig. Recreo → Configuration shows them all together.
    [CreateAssetMenu(menuName = "Recreo/Config/Play Field")]
    public class PlayFieldConfig : ScriptableObject
    {
        [Header("Items on screen")]
        [Tooltip("Width and height of an item on screen, in pixels of the 1920 × 1080 layout. The spawn area's margins and the golden glow follow it.")]
        [SerializeField, Range(100f, 400f)] float itemSize = 190f;
        [Tooltip("How far the 3D picture reaches past the item on each side (pixels), so the timer outline has room.")]
        [SerializeField, Range(0f, 80f)] float modelOverhang = 25f;
        [Tooltip("A new item appears at least this far from the others when there is room (pixels).")]
        [SerializeField, Range(0f, 600f)] float minSpawnDistance = 230f;
        [Tooltip("An item with this many seconds left is announced once, for the item-warning sound slot.")]
        [SerializeField, Range(0f, 5f)] float warningSeconds = 2f;

        [Header("3D items")]
        [Tooltip("Resolution of each item's 3D picture (square). Higher is sharper but costs more, especially on phones.")]
        [SerializeField, Range(64, 1024)] int itemTextureSize = 256;
        [Tooltip("Direction from the item to its camera: a little from above and the right, like the Blender renders.")]
        [SerializeField] Vector3 itemViewDirection = new(0.35f, 0.45f, -1f);
        [Tooltip("Room around the model inside its picture. Lower = a bigger model (1 = it touches the edges while it spins).")]
        [SerializeField, Range(1f, 2f)] float itemPadding = 1.15f;
        [Tooltip("How fast items turn, in degrees per second (60 = one turn in 6 s; 0 = no spin).")]
        [SerializeField, Range(0f, 360f)] float spinDegreesPerSecond = 60f;
        [Tooltip("The angle an item starts at, and keeps with Reduce animations (the FBX's front faces away in Unity, hence 180 + 20).")]
        [SerializeField, Range(0f, 360f)] float itemRestYaw = 200f;

        [Header("Timer outline (D48)")]
        [Tooltip("Outline thickness, in pixels of the item's 3D picture.")]
        [SerializeField, Range(0f, 20f)] float outlineWidth = 5f;
        [Tooltip("The thin dark band just outside the outline, so a white outline shows on light backgrounds. 0 = off.")]
        [SerializeField, Range(0f, 1f)] float darkEdgeStrength = 0.45f;
        [SerializeField, Range(0f, 10f)] float darkEdgeWidth = 2f;
        [Tooltip("Above this share of the item's time left the outline is the full colour (0.55 = 55 %).")]
        [SerializeField, Range(0f, 1f)] float whiteUntil = 0.55f;
        [Tooltip("Share of time left where the outline is yellow. Keep the four shares in order: white > yellow > orange > red.")]
        [SerializeField, Range(0f, 1f)] float yellowAt = 0.5f;
        [SerializeField, Range(0f, 1f)] float orangeAt = 0.3f;
        [Tooltip("From this share of time left until the item is gone, the outline is red.")]
        [SerializeField, Range(0f, 1f)] float redAt = 0.15f;
        [SerializeField] Color fullColor = Color.white;
        [SerializeField] Color yellowColor = new(1f, 0.86f, 0.18f);
        [SerializeField] Color orangeColor = new(1f, 0.55f, 0.1f);
        [SerializeField] Color redColor = new(0.9f, 0.18f, 0.14f);

        [Header("3D bins")]
        [Tooltip("Size of each bin's 3D picture on screen (pixels). It stands on the bottom edge of the bin's 300 × 300 drop area.")]
        [SerializeField] Vector2 binSize = new(400f, 500f);
        [Tooltip("Width of each bin's 3D picture in texture pixels; the height follows Bin Size's shape, so the bin never looks stretched.")]
        [SerializeField, Range(64, 1024)] int binTextureWidth = 320;
        [Tooltip("Direction from the bin to its camera: straight on, a little from above.")]
        [SerializeField] Vector3 binViewDirection = new(0f, 0.22f, -1f);
        [Tooltip("Room around the bin (lid open) inside its picture. Lower = a bigger bin.")]
        [SerializeField, Range(1f, 2f)] float binPadding = 1.03f;
        [Tooltip("Turns the bin so its label faces the camera (the FBX's front faces away in Unity).")]
        [SerializeField, Range(0f, 360f)] float binYaw = 180f;
        [Tooltip("The lid's rotation when fully open, around the hinge's own axis below (Blender: −110° on X).")]
        [SerializeField, Range(-180f, 180f)] float lidOpenDegrees = -110f;
        [SerializeField] Vector3 lidAxis = Vector3.right;
        [Tooltip("How long the lid takes to open or close (game time; instant with Reduce animations).")]
        [SerializeField, Range(0f, 1f)] float lidSeconds = 0.2f;
        [Tooltip("After a drop, the lid stays open this long while the item goes in.")]
        [SerializeField, Range(0f, 2f)] float lidHoldSeconds = 0.35f;

        [Header("3D rendering")]
        [Tooltip("Index of the 3D (Forward) renderer in UniversalRP.asset's renderer list.")]
        [SerializeField, Min(0)] int rendererIndex = 1;
        [Tooltip("The layer the 3D models live on. The main camera must leave it out.")]
        [SerializeField] string layerName = "Models3D";
        [Tooltip("Smoothing of the 3D pictures' edges (1, 2, 4 or 8 samples). Lower is cheaper.")]
        [SerializeField, Range(1, 8)] int antiAliasing = 4;
        [Tooltip("Flat ambient light for the 3D models, so their shaded sides aren't black.")]
        [SerializeField] Color ambient = new(0.55f, 0.56f, 0.6f);

        [Header("Skill check: the rounds (D56)")]
        [Tooltip("How many rounds in one skill check. Every round is played; the hits are counted.")]
        [SerializeField, Range(1, 10)] int skillRounds = 5;
        [Tooltip("How long the needle takes for one turn in the first round, in seconds (real time: the game is paused).")]
        [SerializeField, Range(0.3f, 4f)] float skillFirstSweepSeconds = 2f;
        [Tooltip("The same for the last round. The rounds in between ease from the first to the last.")]
        [SerializeField, Range(0.3f, 4f)] float skillLastSweepSeconds = 1.1f;
        [Tooltip("How wide the green zone is in the first round, in degrees. Wider = easier.")]
        [SerializeField, Range(5f, 180f)] float skillFirstZoneDegrees = 70f;
        [Tooltip("The same for the last round.")]
        [SerializeField, Range(5f, 180f)] float skillLastZoneDegrees = 30f;
        [Tooltip("Each round's zone starts somewhere between these two angles (clockwise from 12 o'clock), never where the needle starts; it always ends before 12 o'clock.")]
        [SerializeField, Range(0f, 359f)] float skillZoneEarliest = 90f;
        [SerializeField, Range(0f, 359f)] float skillZoneLatest = 270f;
        [Tooltip("The pause between two rounds, in seconds.")]
        [SerializeField, Range(0f, 2f)] float skillGapSeconds = 0.2f;
        [Tooltip("D94 (the beta's F2): the heads-up before each round's needle moves, in seconds: the zone shows, the warning sound plays and the ring flashes. Also before a full or contaminated bin's check. 0 = no heads-up.")]
        [SerializeField, Range(0f, 2f)] float skillWarnSeconds = 0.3f;
        [Tooltip("How long the result stays up before the game carries on, in seconds.")]
        [SerializeField, Range(0.3f, 5f)] float skillResultSeconds = 1.4f;

        [Header("Skill check: the token (D56)")]
        [Tooltip("The token's size on screen, in pixels. How many appear and for how long: each level (Levels tab) and ChallengeConfig.")]
        [SerializeField, Range(60f, 300f)] float skillTokenSize = 110f;
        [Tooltip("How much the token grows when it pulses (1 = no pulse).")]
        [SerializeField, Range(1f, 1.5f)] float skillTokenPulse = 1.12f;
        [Tooltip("Seconds for one pulse.")]
        [SerializeField, Range(0.2f, 3f)] float skillTokenPulseSeconds = 0.8f;

        [Header("Mystery item look (D52)")]
        [Tooltip("The colour of a mystery item's silhouette.")]
        [SerializeField] Color silhouetteColor = new(0.12f, 0.14f, 0.18f);
        [Tooltip("How long a mystery item takes to show its colours once it is pointed at or picked up.")]
        [SerializeField, Range(0f, 1f)] float mysteryRevealSeconds = 0.25f;

        [Header("Freeze power-up (D53)")]
        [Tooltip("First-try sorts in a row that charge one Freeze.")]
        [SerializeField, Range(1, 20)] int freezeStreak = 5;
        [Tooltip("How many Freezes can be saved up at once (0 = Freeze off).")]
        [SerializeField, Range(0, 5)] int freezeMaxCharges = 1;
        [Tooltip("How long a Freeze stops every item's countdown (game time). The level clock keeps running.")]
        [SerializeField, Range(0.5f, 10f)] float freezeSeconds = 3f;
        [Tooltip("The timer outline's colour while items are frozen.")]
        [SerializeField] Color freezeColor = new(0.55f, 0.85f, 1f);

        [Header("Freeze meter look (D62)")]
        [Tooltip("The liquid's colour as it fills the Freeze button from the bottom.")]
        [SerializeField] Color freezeLiquidColor = new(0.45f, 0.78f, 1f, 0.95f);
        [Tooltip("The bright line on the liquid's surface.")]
        [SerializeField] Color freezeSurfaceColor = new(0.92f, 0.98f, 1f, 1f);
        [Tooltip("How tall the waves on the liquid are (share of the button; 0 = flat). Still with Reduce animations.")]
        [SerializeField, Range(0f, 0.1f)] float freezeWaveHeight = 0.025f;
        [Tooltip("The halo's colour when a Freeze is ready.")]
        [SerializeField] Color freezeReadyGlowColor = new(0.55f, 0.9f, 1f, 0.9f);

        [Header("Bin feedback (D63)")]
        [Tooltip("The glow on the bin an item was wrongly dropped on.")]
        [SerializeField] Color wrongGlowColor = new(0.95f, 0.22f, 0.18f, 1f);
        [Tooltip("The glow on the correct bin while the guide shows its hint.")]
        [SerializeField] Color hintGlowColor = new(0.28f, 0.86f, 0.46f, 1f);
        [Tooltip("How far the glow reaches past the bin's shape, in pixels.")]
        [SerializeField, Range(0f, 60f)] float glowSpread = 16f;
        [Tooltip("How soft the glow is, in pixels.")]
        [SerializeField, Range(1f, 60f)] float glowSoftness = 18f;
        [Tooltip("How strong the glow is at its brightest.")]
        [SerializeField, Range(0f, 1f)] float glowStrength = 0.85f;
        [Tooltip("How long the red flash lasts after a wrong drop (seconds).")]
        [SerializeField, Range(0.1f, 2f)] float wrongFlashSeconds = 0.55f;
        [Tooltip("Seconds for one pulse of the green hint glow.")]
        [SerializeField, Range(0.2f, 3f)] float hintPulseSeconds = 0.9f;

        [Header("Full bins (D64)")]
        [Tooltip("Off (since 4 Nov 2026): only the player's correct sorts fill a bin. On: a missed item that flies into its bin fills it too, so bins fill faster. How many items fill a bin: each level's and Challenge's Bin Capacity.")]
        [SerializeField] bool missesFillBins;
        [Tooltip("How long the player holds a full bin (mouse or finger) before its skill check starts (seconds).")]
        [SerializeField, Range(0.1f, 2f)] float emptyHoldSeconds = 0.5f;
        [Tooltip("The emptying skill check: how long the needle takes for one turn (seconds, real time: the game is paused).")]
        [SerializeField, Range(0.3f, 4f)] float emptySweepSeconds = 1.3f;
        [Tooltip("The emptying skill check's green zone, in degrees. Wider = easier.")]
        [SerializeField, Range(5f, 180f)] float emptyZoneDegrees = 55f;
        [Tooltip("The colour a bin is tinted towards as it fills (placeholder dirt until the dirty and full models exist).")]
        [SerializeField] Color dirtColor = new(0.46f, 0.36f, 0.22f, 1f);
        [Tooltip("How far a full bin is tinted towards the dirt colour (0 = not at all, 1 = completely).")]
        [SerializeField, Range(0f, 1f)] float maxDirt = 0.45f;
        [Tooltip("A bin swaps to its dirty model (if it has one) from this share full.")]
        [SerializeField, Range(0f, 1f)] float dirtyModelFrom = 0.5f;

        [Header("Bin contamination (D89)")]
        [Tooltip("The grime colour a bin is tinted towards with each wrong sort dropped on it (the dirt from contamination, on top of the full-bin models). How many wrong sorts contaminate a bin: each level's Contaminate After.")]
        [SerializeField] Color grimeColor = new(0.42f, 0.38f, 0.2f, 1f);
        [Tooltip("How far a contaminated bin is tinted towards the grime colour (0 = not at all, 1 = completely). Each wrong sort before that adds an equal step.")]
        [SerializeField, Range(0f, 1f)] float maxGrime = 0.6f;
        [Tooltip("The steady glow around a contaminated bin until it is cleaned.")]
        [SerializeField] Color contaminatedGlowColor = new(0.55f, 0.6f, 0.12f, 1f);
        [Tooltip("The contaminated glow's strength, as a share of Glow Strength.")]
        [SerializeField, Range(0f, 1f)] float contaminatedGlowStrength = 0.8f;

        [Header("Stray cat (D116)")]
        [Tooltip("How big the cat is on screen, in pixels at 1920 × 1080. His whole square can be tapped.")]
        [SerializeField, Range(150f, 500f)] float catSize = 390f;
        [Tooltip("Pixels a second on his way to the item.")]
        [SerializeField, Range(100f, 1500f)] float catRunSpeed = 520f;
        [Tooltip("Pixels a second with the item in his mouth: lower = more time to tap him.")]
        [SerializeField, Range(100f, 1500f)] float catCarrySpeed = 430f;
        [Tooltip("Pixels a second when he runs away with nothing.")]
        [SerializeField, Range(100f, 3000f)] float catFleeSpeed = 1200f;
        [Tooltip("Pixels a second when he drops from above onto an item (D124).")]
        [SerializeField, Range(500f, 4000f)] float catFallSpeed = 1700f;

        [Header("Tied bag (D117)")]
        [Tooltip("How big the bag is on screen, in pixels at 1920 × 1080.")]
        [SerializeField, Range(150f, 500f)] float bagSize = 290f;
        [Tooltip("How many taps open it.")]
        [SerializeField, Range(1, 10)] int bagTaps = 3;

        [Header("Careless passer-by (D120)")]
        [Tooltip("How tall their picture is on screen, in pixels at 1920 × 1080 (it shows them from the knees up).")]
        [SerializeField, Range(500f, 1500f)] float passerBySize = 700f;
        [Tooltip("How fast they walk past, in pixels a second.")]
        [SerializeField, Range(200f, 1500f)] float passerBySpeed = 430f;
        [Tooltip("How big a thrown item is when it hits the screen (1 = its normal size).")]
        [SerializeField, Range(1f, 4f)] float thrownItemScale = 2.4f;

        [Header("Bin label (D88)")]
        [Tooltip("The picture on the label of each 3D bin's front, printed on the model itself (designed in Figma, 2 Dec 2026; CategoryCatalog → Bin Label Marker and Bin Label Stencil). Marker Sticker: a paper sticker tinted toward the bin's colour, drawn by hand, the name in Permanent Marker. Stencil Spray: sprayed through a stencil straight onto the bin, the name in Saira Stencil One. Changes at once, also during play.")]
        [SerializeField] BinLabelStyle binLabelStyle = BinLabelStyle.MarkerSticker;
        [Tooltip("Draw the bin labels smoothly while the rest of the bin keeps the toon style's pixel look (a style with Pixel Size 2 or more), so their text stays readable (the developer, 3 Dec 2026: the text was too pixelated). Works with the three Recreo toon styles (not the third-party ones); off = the label in blocks like the bin.")]
        [SerializeField] bool crispBinLabels = true;

        [Header("Rescue a missed item (D54)")]
        [Tooltip("How long a missed item can be tapped to rescue it, from when it runs out (game time). It holds still long enough for this even with Reduce animations.")]
        [SerializeField, Range(0.3f, 3f)] float rescueWindowSeconds = 1.1f;
        [Tooltip("How long a rescued item stays before it is missed for good.")]
        [SerializeField, Range(1f, 10f)] float rescueLifetimeSeconds = 3f;

        [Header("Timing")]
        [Tooltip("The clock turns red, and pulses every second, with this many seconds left.")]
        [SerializeField, Range(0f, 60f)] float clockWarningSeconds = 10f;
        [Tooltip("After the last item, the results (or the Challenge end card) wait this long so the last animation can finish. A missed item's note and flight take about 1.1 s.")]
        [SerializeField, Range(0f, 5f)] float resultsDelaySeconds = 1.3f;

        public float ItemSize => itemSize;
        public float ModelOverhang => modelOverhang;
        public float MinSpawnDistance => minSpawnDistance;
        public float WarningSeconds => warningSeconds;

        public int ItemTextureSize => itemTextureSize;
        public Vector3 ItemViewDirection => itemViewDirection;
        public float ItemPadding => itemPadding;
        public float SpinDegreesPerSecond => spinDegreesPerSecond;
        public float ItemRestYaw => itemRestYaw;

        public float OutlineWidth => outlineWidth;
        public float DarkEdgeStrength => darkEdgeStrength;
        public float DarkEdgeWidth => darkEdgeWidth;
        public float WhiteUntil => whiteUntil;
        public float YellowAt => yellowAt;
        public float OrangeAt => orangeAt;
        public float RedAt => redAt;
        public Color FullColor => fullColor;
        public Color YellowColor => yellowColor;
        public Color OrangeColor => orangeColor;
        public Color RedColor => redColor;

        public Vector2 BinSize => binSize;
        /// The bin picture's texture size: Bin Texture Width wide, as tall as Bin Size's shape needs.
        public Vector2Int BinTextureSize => new(binTextureWidth,
            Mathf.Max(1, Mathf.RoundToInt(binTextureWidth * binSize.y / Mathf.Max(1f, binSize.x))));
        public Vector3 BinViewDirection => binViewDirection;
        public float BinPadding => binPadding;
        public float BinYaw => binYaw;
        public float LidOpenDegrees => lidOpenDegrees;
        public Vector3 LidAxis => lidAxis;
        public float LidSeconds => lidSeconds;
        public float LidHoldSeconds => lidHoldSeconds;

        public int RendererIndex => rendererIndex;
        public string LayerName => layerName;
        public int AntiAliasing => antiAliasing;
        public Color Ambient => ambient;

        public int SkillRounds => skillRounds;
        public float SkillFirstSweepSeconds => skillFirstSweepSeconds;
        public float SkillLastSweepSeconds => skillLastSweepSeconds;
        public float SkillFirstZoneDegrees => skillFirstZoneDegrees;
        public float SkillLastZoneDegrees => skillLastZoneDegrees;
        public float SkillZoneEarliest => skillZoneEarliest;
        public float SkillZoneLatest => skillZoneLatest;
        public float SkillGapSeconds => skillGapSeconds;
        public float SkillWarnSeconds => skillWarnSeconds;
        public float SkillResultSeconds => skillResultSeconds;
        public float SkillTokenSize => skillTokenSize;
        public float SkillTokenPulse => skillTokenPulse;
        public float SkillTokenPulseSeconds => skillTokenPulseSeconds;

        public Color SilhouetteColor => silhouetteColor;
        public float MysteryRevealSeconds => mysteryRevealSeconds;
        public int FreezeStreak => freezeStreak;
        public int FreezeMaxCharges => freezeMaxCharges;
        public float FreezeSeconds => freezeSeconds;
        public Color FreezeColor => freezeColor;
        public Color FreezeLiquidColor => freezeLiquidColor;
        public Color FreezeSurfaceColor => freezeSurfaceColor;
        public float FreezeWaveHeight => freezeWaveHeight;
        public Color FreezeReadyGlowColor => freezeReadyGlowColor;
        public Color WrongGlowColor => wrongGlowColor;
        public Color HintGlowColor => hintGlowColor;
        public float GlowSpread => glowSpread;
        public float GlowSoftness => glowSoftness;
        public float GlowStrength => glowStrength;
        public float WrongFlashSeconds => wrongFlashSeconds;
        public float HintPulseSeconds => hintPulseSeconds;
        public bool MissesFillBins => missesFillBins;
        public float EmptyHoldSeconds => emptyHoldSeconds;
        public float EmptySweepSeconds => emptySweepSeconds;
        public float EmptyZoneDegrees => emptyZoneDegrees;
        public Color DirtColor => dirtColor;
        public float MaxDirt => maxDirt;
        public float DirtyModelFrom => dirtyModelFrom;
        public Color GrimeColor => grimeColor;
        public float MaxGrime => maxGrime;
        public Color ContaminatedGlowColor => contaminatedGlowColor;
        public float ContaminatedGlowStrength => contaminatedGlowStrength;
        public BinLabelStyle BinLabelStyle => binLabelStyle;
        public float CatSize => catSize;
        public float CatRunSpeed => catRunSpeed;
        public float CatCarrySpeed => catCarrySpeed;
        public float CatFleeSpeed => catFleeSpeed;
        public float CatFallSpeed => catFallSpeed;
        public float BagSize => bagSize;
        public int BagTaps => bagTaps;
        public float PasserBySize => passerBySize;
        public float PasserBySpeed => passerBySpeed;
        public float ThrownItemScale => thrownItemScale;
        public bool CrispBinLabels => crispBinLabels;
        public float RescueWindowSeconds => rescueWindowSeconds;
        public float RescueLifetimeSeconds => rescueLifetimeSeconds;

        public float ClockWarningSeconds => clockWarningSeconds;
        public float ResultsDelaySeconds => resultsDelaySeconds;
    }
}
