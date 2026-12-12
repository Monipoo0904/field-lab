#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Field Lab: Species Scanner - scene builder.
// Menu: Field Lab > Finish Game Scene   (rebuilds the whole UI, places all art, wires the scripts)
//       Field Lab > Build for Web (phones)
//       Field Lab > Build Android APK
public static class FieldLabBuilder
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string Art = "Assets/FieldLab_Art/";
    const string AutoFlag = "Assets/Editor/FieldLab_AutoBuild.txt";

    static readonly Color Dark = new Color32(20, 40, 30, 225);
    static readonly Color Yellow = new Color32(246, 194, 36, 255);
    static readonly Color Ink = new Color32(40, 30, 10, 255);
    static readonly Color Cream = new Color32(250, 247, 236, 255);
    static readonly Color Green = new Color32(90, 140, 70, 255);
    static readonly Color Dim = new Color32(10, 25, 15, 170);

    class Item
    {
        public string obj, file, title, fact;
        public float x, y, w;
        public bool foliage;
        public Item(string obj, string file, float x, float y, float w, string title = null, string fact = null)
        {
            this.obj = obj; this.file = file; this.x = x; this.y = y; this.w = w;
            this.title = title; this.fact = fact; foliage = title == null;
        }
    }

    // Positions are in the 1920x1080 scene (0,0 = center). Order = draw order.
    static readonly Item[] Items =
    {
        new Item("Species_OakTree", "Species/oak_tree", -400, 110, 300, "Oak Tree",
            "A single oak tree can feed hundreds of different kinds of caterpillars, which feed birds."),
        new Item("Species_Owl", "Species/barred_owl", -630, 100, 120, "Barred Owl",
            "Its call sounds like \"Who cooks for you? Who cooks for you all?\""),
        new Item("Species_Bat", "Species/bat", 640, 120, 140, "Bat",
            "One bat can eat hundreds of tiny insects, like mosquitoes, in a single night."),
        new Item("Species_Butterfly", "Species/monarch_butterfly", -140, -70, 110, "Monarch Butterfly",
            "Monarchs can migrate up to 3,000 miles to spend the winter in Mexico."),
        new Item("Species_Heron", "Species/great_blue_heron", 470, -200, 190, "Great Blue Heron",
            "Herons stand perfectly still in shallow water, then strike fast to catch fish."),
        new Item("Species_Alligator", "Species/american_alligator", 60, -340, 230, "American Alligator",
            "Alligators dig \"gator holes\" that hold water for other animals during dry seasons."),
        new Item("Species_Cattail", "Species/cattail", 290, -290, 170, "Cattail",
            "Cattails help clean wetland water by trapping mud and soaking up extra nutrients."),
        new Item("Species_Bumblebee", "Species/bumblebee", 760, -260, 110, "Bumblebee",
            "Bumblebees vibrate flowers to shake the pollen loose. This is called buzz pollination."),
        new Item("Species_Turtle", "Species/box_turtle", -400, -445, 140, "Box Turtle",
            "Box turtles can live more than 50 years. They close their shell like a box to stay safe."),
        new Item("Species_Salamander", "Species/salamander", 730, -420, 150, "Spotted Salamander",
            "Salamanders breathe partly through their skin, so they need clean, damp places to live."),
        new Item("Foliage_Leaves", "Foliage/leaf_cluster", -670, 55, 170),
        new Item("Foliage_Reeds", "Foliage/reeds", 340, -320, 190),
        new Item("Foliage_Bush", "Foliage/bush", -560, -435, 330),
        new Item("Foliage_Fern", "Foliage/fern", 830, -455, 240),
    };

    // ---------------------------------------------------------------- auto-run once
    [InitializeOnLoadMethod]
    static void AutoRun()
    {
        if (!File.Exists(AutoFlag)) return;
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists(AutoFlag) || EditorApplication.isPlayingOrWillChangePlaymode) return;
            AssetDatabase.DeleteAsset(AutoFlag);
            FinishScene();
        };
    }

    // ---------------------------------------------------------------- main build
    [MenuItem("Field Lab/Finish Game Scene")]
    public static void FinishScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Canvas" || root.name == "EventSystem" || root.name == "GameManager")
                Object.DestroyImmediate(root);

        // Canvas: "Expand" keeps the full 1920x1080 scene visible on every screen shape.
        var canvasGO = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = 5;
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var canvas = canvasGO.transform;

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Sprite bgSprite = LoadSprite("Background/forest_wetland_background");

        // Fills the screen edges on phones that are wider than 16:9.
        var fill = UI("BackgroundFill", canvas);
        Stretch(fill);
        Img(fill, Color.white, bgSprite, false, false);
        var fitter = fill.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 1920f / 1080f;

        var sceneBg = UI("SceneBackground", canvas);
        Place(sceneBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080));
        Img(sceneBg, Color.white, bgSprite, false, false);

        // ---------------- Game panel
        var gamePanel = UI("GamePanel", canvas);
        Stretch(gamePanel);
        var world = UI("Scene", gamePanel.transform);
        Place(world, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 1080));

        foreach (var it in Items)
        {
            Sprite s = LoadSprite(it.file);
            float h = s != null ? it.w * s.rect.height / s.rect.width : it.w;
            var go = UI(it.obj, world.transform);
            Place(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(it.x, it.y), new Vector2(it.w, h));
            var img = go.AddComponent<Image>();
            img.sprite = s;
            img.preserveAspect = true;
            if (it.foliage)
            {
                img.raycastTarget = false;
            }
            else
            {
                var btn = go.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                var sp = go.AddComponent<Species>();
                sp.speciesName = it.title;
                sp.fact = it.fact;
                sp.hiddenAlpha = 0.8f;
            }
        }

        var counterText = Pill(gamePanel.transform, "CounterText", new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -30), new Vector2(340, 84), "Found: 0 / 10");
        var timerText = Pill(gamePanel.transform, "TimerText", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -30), new Vector2(200, 84), "0:00");
        var hintButton = MakeButton(gamePanel.transform, "HintButton", "Hint", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(220, 84), 40);

        // ---------------- Start panel
        var startPanel = UI("StartPanel", canvas);
        Stretch(startPanel);
        Img(startPanel, Dim, null, false, true);
        Label(startPanel.transform, "Title", "Field Lab", 150, Color.white, true, new Vector2(0, 230), new Vector2(1600, 180));
        Label(startPanel.transform, "Subtitle", "Species Scanner", 70, new Color32(220, 240, 210, 255), false, new Vector2(0, 110), new Vector2(1600, 100));
        Label(startPanel.transform, "Instructions", "Find all 10 hidden plants and animals. Tap one to scan it.", 40, new Color32(230, 240, 225, 255), false, new Vector2(0, 0), new Vector2(1600, 70));
        var playButton = MakeButton(startPanel.transform, "PlayButton", "Start Exploring", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(540, 130), 52);

        // ---------------- Fact card
        var factGO = UI("FactCard", canvas);
        Stretch(factGO);
        Img(factGO, new Color(0, 0, 0, 0.55f), null, false, true); // also blocks taps behind it
        var card = UI("Card", factGO.transform);
        Place(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100, 620));
        Img(card, Cream, Rounded(), true, true);
        var frame = UI("PictureFrame", card.transform);
        Place(frame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-330, 50), new Vector2(340, 340));
        Img(frame, new Color32(222, 236, 210, 255), Rounded(), true, false);
        var picGO = UI("Picture", frame.transform);
        Place(picGO, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(310, 310));
        var picture = picGO.AddComponent<Image>();
        picture.preserveAspect = true;
        picture.raycastTarget = false;
        Label(card.transform, "FoundLabel", "SPECIES FOUND!", 32, Green, true, new Vector2(190, 235), new Vector2(620, 50), TextAlignmentOptions.Left);
        var factTitle = Label(card.transform, "Title", "Species", 64, new Color32(40, 40, 30, 255), true, new Vector2(190, 170), new Vector2(620, 90), TextAlignmentOptions.Left);
        var factText = Label(card.transform, "Fact", "Fact goes here.", 38, new Color32(60, 60, 50, 255), false, new Vector2(190, 10), new Vector2(620, 220), TextAlignmentOptions.TopLeft);
        var closeButton = MakeButton(card.transform, "CloseButton", "Add to Field Guide", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -220), new Vector2(540, 110), 44);
        var factCard = factGO.AddComponent<FactCard>();
        factCard.titleText = factTitle;
        factCard.factText = factText;
        factCard.pictureImage = picture;
        factCard.closeButton = closeButton;

        // ---------------- End panel
        var endPanel = UI("EndPanel", canvas);
        Stretch(endPanel);
        Img(endPanel, Dim, null, false, true);
        Label(endPanel.transform, "Title", "Field Guide Complete!", 110, Color.white, true, new Vector2(0, 250), new Vector2(1700, 140));
        var endText = Label(endPanel.transform, "EndText", "You found all 10 species!", 48, new Color32(230, 240, 225, 255), false, new Vector2(0, 120), new Vector2(1600, 130));
        int n = 0;
        foreach (var it in Items)
        {
            if (it.foliage) continue;
            var tile = UI("Icon_" + it.title, endPanel.transform);
            Place(tile, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-585 + n * 130, -20), new Vector2(120, 120));
            Img(tile, new Color(1, 1, 1, 0.25f), Rounded(), true, false);
            var icon = UI("Picture", tile.transform);
            Place(icon, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(105, 105));
            var ii = icon.AddComponent<Image>();
            ii.sprite = LoadSprite(it.file);
            ii.preserveAspect = true;
            ii.raycastTarget = false;
            n++;
        }
        var playAgain = MakeButton(endPanel.transform, "PlayAgainButton", "Play Again", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -230), new Vector2(460, 130), 52);

        // ---------------- Game manager
        var gmGO = new GameObject("GameManager");
        var gm = gmGO.AddComponent<GameManager>();
        gm.startPanel = startPanel;
        gm.gamePanel = gamePanel;
        gm.endPanel = endPanel;
        gm.factCard = factCard;
        gm.playButton = playButton;
        gm.hintButton = hintButton;
        gm.playAgainButton = playAgain;
        gm.counterText = counterText;
        gm.timerText = timerText;
        gm.endText = endText;

        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        factGO.SetActive(false);
        endPanel.SetActive(false);

        // ---------------- Player settings for phones
        PlayerSettings.companyName = "Team Apex";
        PlayerSettings.productName = "Field Lab";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Field Lab: scene finished and saved. Press Play to test.");
        EditorUtility.DisplayDialog("Field Lab", "The game scene is finished and saved.\n\nPress Play to test it, then use Field Lab > Build for Web (phones).", "OK");
    }

    // ---------------------------------------------------------------- builds
    [MenuItem("Field Lab/Build for Web (phones)")]
    public static void BuildWeb()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Field Lab", "WebGL Build Support isn't installed.\n\nUnity Hub > Installs > 2021.3.28f1 > gear icon > Add modules > WebGL Build Support.", "OK");
            return;
        }
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        string outDir = Path.GetFullPath("Builds/FieldLabWeb");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, outDir, BuildTarget.WebGL, BuildOptions.None);
        Finish(report, outDir);
    }

    [MenuItem("Field Lab/Build Android APK")]
    public static void BuildAndroid()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            EditorUtility.DisplayDialog("Field Lab", "Android Build Support isn't installed.\n\nUnity Hub > Installs > 2021.3.28f1 > gear icon > Add modules > Android Build Support.", "OK");
            return;
        }
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.teamapex.fieldlab");
        Directory.CreateDirectory("Builds");
        string outFile = Path.GetFullPath("Builds/FieldLab.apk");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, outFile, BuildTarget.Android, BuildOptions.None);
        Finish(report, outFile);
    }

    static void Finish(UnityEditor.Build.Reporting.BuildReport report, string path)
    {
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder(path);
            EditorUtility.DisplayDialog("Field Lab", "Build finished:\n" + path, "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Field Lab", "Build failed. Check the Console for the red error.", "OK");
        }
    }

    // ---------------------------------------------------------------- helpers
    static Sprite LoadSprite(string file)
    {
        string path = Art + file + ".png";
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.SaveAndReimport();
        }
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogWarning("Field Lab: missing picture " + path);
        return s;
    }

    static Sprite Rounded()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    static GameObject UI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        return go;
    }

    static RectTransform Stretch(GameObject go)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    static RectTransform Place(GameObject go, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static Image Img(GameObject go, Color c, Sprite s, bool sliced, bool raycast)
    {
        var img = go.AddComponent<Image>();
        img.color = c;
        img.sprite = s;
        img.raycastTarget = raycast;
        if (sliced && s != null)
        {
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 0.3f; // rounder corners
        }
        return img;
    }

    static TextMeshProUGUI Label(Transform parent, string name, string text, float size, Color c, bool bold,
                                 Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var go = UI(name, parent);
        Place(go, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, box);
        return SetText(go, text, size, c, bold, align);
    }

    static TextMeshProUGUI SetText(GameObject go, string text, float size, Color c, bool bold, TextAlignmentOptions align)
    {
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = c;
        t.alignment = align;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.raycastTarget = false;
        return t;
    }

    static TextMeshProUGUI Pill(Transform parent, string name, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, string text)
    {
        var bg = UI(name + "Pill", parent);
        Place(bg, anchor, pivot, pos, size);
        Img(bg, Dark, Rounded(), true, false);
        var label = UI(name, bg.transform);
        Stretch(label);
        return SetText(label, text, 40, Color.white, true, TextAlignmentOptions.Center);
    }

    static Button MakeButton(Transform parent, string name, string text, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, float fontSize)
    {
        var go = UI(name, parent);
        Place(go, anchor, pivot, pos, size);
        var img = Img(go, Yellow, Rounded(), true, true);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var label = UI("Label", go.transform);
        Stretch(label);
        SetText(label, text, fontSize, Ink, true, TextAlignmentOptions.Center);
        return btn;
    }
}
#endif
