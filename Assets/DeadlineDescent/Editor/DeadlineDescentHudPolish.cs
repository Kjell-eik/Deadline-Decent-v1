using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeadlineDescent.EditorTools
{
    public static class DeadlineDescentHudPolish
    {
        private const string Root = "Assets/DeadlineDescent";
        private const string UiSpriteFolder = Root + "/Sprites/UI";
        private const string GameScenePath = Root + "/Scenes/GameScene.unity";
        private const string FullHeartPath = UiSpriteFolder + "/Heart_Full.png";
        private const string EmptyHeartPath = UiSpriteFolder + "/Heart_Empty.png";

        [MenuItem("Deadline Descent/Polish HUD Hearts")]
        public static void PolishHudHearts()
        {
            EnsureFolder(UiSpriteFolder);
            CreateHeartSprite(FullHeartPath, false);
            CreateHeartSprite(EmptyHeartPath, true);
            AssetDatabase.Refresh();

            Sprite fullHeart = AssetDatabase.LoadAssetAtPath<Sprite>(FullHeartPath);
            Sprite emptyHeart = AssetDatabase.LoadAssetAtPath<Sprite>(EmptyHeartPath);

            Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
            UIManager ui = Object.FindAnyObjectByType<UIManager>(FindObjectsInactive.Include);
            if (ui == null || ui.hudPanel == null)
            {
                Debug.LogWarning("Could not find UIManager/HUDPanel for heart HUD polish.");
                return;
            }

            RectTransform hudRect = ui.hudPanel.GetComponent<RectTransform>();
            if (hudRect != null)
            {
                hudRect.anchorMin = new Vector2(0f, 1f);
                hudRect.anchorMax = new Vector2(0f, 1f);
                hudRect.pivot = new Vector2(0f, 1f);
                hudRect.sizeDelta = new Vector2(650f, 142f);
                hudRect.anchoredPosition = new Vector2(16f, -16f);
            }

            if (ui.healthText != null)
            {
                RectTransform healthRect = ui.healthText.rectTransform;
                healthRect.anchorMin = new Vector2(0f, 1f);
                healthRect.anchorMax = new Vector2(0f, 1f);
                healthRect.anchoredPosition = new Vector2(22f, -28f);
                healthRect.sizeDelta = new Vector2(132f, 40f);
                ui.healthText.fontSize = 22;
                ui.healthText.alignment = TextAnchor.MiddleLeft;
                ui.healthText.text = "Health: 3 / 3";
            }

            if (ui.objectiveText != null)
            {
                RectTransform objectiveRect = ui.objectiveText.rectTransform;
                objectiveRect.anchorMin = new Vector2(0f, 1f);
                objectiveRect.anchorMax = new Vector2(0f, 1f);
                objectiveRect.anchoredPosition = new Vector2(22f, -92f);
                objectiveRect.sizeDelta = new Vector2(600f, 68f);
                ui.objectiveText.fontSize = 20;
                ui.objectiveText.alignment = TextAnchor.MiddleLeft;
                ui.objectiveText.horizontalOverflow = HorizontalWrapMode.Wrap;
                ui.objectiveText.verticalOverflow = VerticalWrapMode.Overflow;
                ui.objectiveText.text = "Goal: Defeat every professor.";
            }

            Image[] hearts = CreateHeartImages(ui.hudPanel.transform, fullHeart);
            ui.heartImages = hearts;
            ui.fullHeartSprite = fullHeart;
            ui.emptyHeartSprite = emptyHeart;
            ui.fullHeartColor = Color.white;
            ui.emptyHeartColor = new Color(1f, 1f, 1f, 0.45f);
            ui.SetHealth(3, 3);

            EditorUtility.SetDirty(ui);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Deadline Descent HUD hearts polished.");
        }

        private static Image[] CreateHeartImages(Transform hudRoot, Sprite fullHeart)
        {
            Transform oldRoot = hudRoot.Find("HealthHearts");
            if (oldRoot != null)
            {
                Object.DestroyImmediate(oldRoot.gameObject);
            }

            GameObject heartsRoot = new GameObject("HealthHearts");
            heartsRoot.transform.SetParent(hudRoot, false);
            RectTransform rootRect = heartsRoot.AddComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0f, 1f);
            rootRect.anchorMax = new Vector2(0f, 1f);
            rootRect.pivot = new Vector2(0f, 0.5f);
            rootRect.anchoredPosition = new Vector2(156f, -29f);
            rootRect.sizeDelta = new Vector2(160f, 46f);

            Image[] hearts = new Image[3];
            for (int i = 0; i < hearts.Length; i++)
            {
                GameObject heartObject = new GameObject("Heart_" + (i + 1));
                heartObject.transform.SetParent(heartsRoot.transform, false);
                RectTransform rect = heartObject.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0f, 0.5f);
                rect.anchorMax = new Vector2(0f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(18f + i * 38f, 0f);
                rect.sizeDelta = new Vector2(34f, 34f);

                Image image = heartObject.AddComponent<Image>();
                image.sprite = fullHeart;
                image.preserveAspect = true;
                image.raycastTarget = false;
                hearts[i] = image;
            }

            return hearts;
        }

        private static void CreateHeartSprite(string path, bool empty)
        {
            Texture2D texture = new Texture2D(24, 24, TextureFormat.RGBA32, false);
            Color clear = Color.clear;
            Color outline = new Color(0.16f, 0.02f, 0.03f, 1f);
            Color fill = empty ? new Color(0.20f, 0.05f, 0.06f, 0.55f) : new Color(0.95f, 0.08f, 0.13f, 1f);
            Color highlight = empty ? new Color(0.65f, 0.22f, 0.24f, 0.45f) : new Color(1f, 0.42f, 0.43f, 1f);

            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    texture.SetPixel(x, y, clear);
                }
            }

            string[] rows =
            {
                "........................",
                "........................",
                ".....####......####.....",
                "...########..########...",
                "..####################..",
                ".######################.",
                ".######################.",
                ".######################.",
                "..####################..",
                "..####################..",
                "...##################...",
                "....################....",
                ".....##############.....",
                "......############......",
                ".......##########.......",
                "........########........",
                ".........######.........",
                "..........####..........",
                "...........##...........",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................"
            };

            for (int row = 0; row < rows.Length; row++)
            {
                int y = texture.height - 1 - row;
                for (int x = 0; x < rows[row].Length; x++)
                {
                    if (rows[row][x] != '#')
                    {
                        continue;
                    }

                    bool border = IsBorder(rows, row, x);
                    texture.SetPixel(x, y, border ? outline : fill);
                }
            }

            DrawRect(texture, 7, 16, 4, 2, highlight);
            DrawRect(texture, 8, 14, 2, 2, highlight);
            texture.Apply();

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 24f;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static bool IsBorder(string[] rows, int row, int x)
        {
            return NeighbourEmpty(rows, row - 1, x)
                || NeighbourEmpty(rows, row + 1, x)
                || NeighbourEmpty(rows, row, x - 1)
                || NeighbourEmpty(rows, row, x + 1);
        }

        private static bool NeighbourEmpty(string[] rows, int row, int x)
        {
            return row < 0 || row >= rows.Length || x < 0 || x >= rows[row].Length || rows[row][x] != '#';
        }

        private static void DrawRect(Texture2D texture, int x, int y, int width, int height, Color color)
        {
            for (int px = x; px < x + width; px++)
            {
                for (int py = y; py < y + height; py++)
                {
                    if (px >= 0 && py >= 0 && px < texture.width && py < texture.height && texture.GetPixel(px, py).a > 0f)
                    {
                        texture.SetPixel(px, py, color);
                    }
                }
            }
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder)?.Replace("\\", "/") ?? "Assets";
            string name = Path.GetFileName(folder);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
