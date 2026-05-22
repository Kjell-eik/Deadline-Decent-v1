using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeadlineDescent.EditorTools
{
    public static class DeadlineDescentAnimationSetup
    {
        private const string Root = "Assets/DeadlineDescent";
        private const string AnimationRoot = Root + "/Animations";
        private const string PlayerAnimationFolder = AnimationRoot + "/Player";
        private const string EnemyAnimationFolder = AnimationRoot + "/Enemy";
        private const string PlayerSheetPath = Root + "/Sprites/Player/022.png";
        private const string EnemySheetPath = Root + "/Sprites/Enemy/mad-professor-overworld-2.0.png";
        private const string PlayerPrefabPath = Root + "/Prefabs/StudentPlayer.prefab";
        private const string EnemyPrefabPath = Root + "/Prefabs/ProfessorEnemy.prefab";
        private const string GameScenePath = Root + "/Scenes/GameScene.unity";
        private const string PlayerControllerPath = PlayerAnimationFolder + "/StudentPlayer.controller";
        private const string EnemyControllerPath = EnemyAnimationFolder + "/ProfessorEnemy.controller";

        private static readonly string[] PlayerRows = { "Down", "Left", "Right", "Up" };
        private static readonly string[] EnemyRows = { "Down", "Left", "Up", "Right" };

        [MenuItem("Deadline Descent/Fix Character Animations")]
        public static void FixCharacterAnimations()
        {
            EnsureFolders();
            ConfigureSpriteSheet(PlayerSheetPath, "student", 3, 4, 21, 32, 16f);
            ConfigureSpriteSheet(EnemySheetPath, "professor", 3, 4, 32, 32, 16f);

            Sprite[] playerSprites = LoadSortedSprites(PlayerSheetPath);
            Sprite[] enemySprites = LoadSortedSprites(EnemySheetPath);

            AnimatorController playerController = BuildController(
                "Player",
                playerSprites,
                PlayerRows,
                PlayerAnimationFolder,
                PlayerControllerPath);
            AnimatorController enemyController = BuildController(
                "Enemy",
                enemySprites,
                EnemyRows,
                EnemyAnimationFolder,
                EnemyControllerPath);

            ConfigurePrefab(PlayerPrefabPath, playerController, playerSprites[1], "Player", 5);
            ConfigurePrefab(EnemyPrefabPath, enemyController, enemySprites[1], "Enemy", 4);
            ConfigureSceneInstances(playerController, enemyController, playerSprites[1], enemySprites[1]);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Deadline Descent character animation setup fixed.");
        }

        private static void EnsureFolders()
        {
            CreateFolderIfMissing(AnimationRoot);
            CreateFolderIfMissing(PlayerAnimationFolder);
            CreateFolderIfMissing(EnemyAnimationFolder);
        }

        private static void CreateFolderIfMissing(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folder)?.Replace("\\", "/") ?? "Assets";
            string name = Path.GetFileName(folder);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void ConfigureSpriteSheet(string path, string prefix, int columns, int rows, int cellWidth, int cellHeight, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                throw new InvalidOperationException("Missing character sprite sheet: " + path);
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

#pragma warning disable 0618
            SpriteMetaData[] sprites = new SpriteMetaData[columns * rows];
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int index = row * columns + column;
                    sprites[index] = new SpriteMetaData
                    {
                        name = $"{prefix}_{index}",
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                        rect = new Rect(column * cellWidth, (rows - 1 - row) * cellHeight, cellWidth, cellHeight)
                    };
                }
            }

            importer.spritesheet = sprites;
#pragma warning restore 0618
            importer.SaveAndReimport();
        }

        private static Sprite[] LoadSortedSprites(string path)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(sprite => SpriteIndex(sprite.name))
                .ToArray();

            if (sprites.Length < 12)
            {
                throw new InvalidOperationException($"Expected 12 sprites in {path}, found {sprites.Length}.");
            }

            return sprites;
        }

        private static int SpriteIndex(string spriteName)
        {
            int separator = spriteName.LastIndexOf('_');
            if (separator >= 0 && int.TryParse(spriteName.Substring(separator + 1), out int index))
            {
                return index;
            }

            return int.MaxValue;
        }

        private static AnimatorController BuildController(string statePrefix, Sprite[] sprites, string[] rowDirections, string clipFolder, string controllerPath)
        {
            List<AnimationClip> clips = new List<AnimationClip>();
            for (int row = 0; row < rowDirections.Length; row++)
            {
                string direction = rowDirections[row];
                int baseIndex = row * 3;
                Sprite first = sprites[baseIndex];
                Sprite middle = sprites[baseIndex + 1];
                Sprite last = sprites[baseIndex + 2];

                clips.Add(CreateSpriteClip(
                    $"{statePrefix}_Idle_{direction}",
                    new[] { middle },
                    clipFolder,
                    false));
                clips.Add(CreateSpriteClip(
                    $"{statePrefix}_Walk_{direction}",
                    new[] { first, middle, last, middle },
                    clipFolder,
                    true));
            }

            AssetDatabase.DeleteAsset(controllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

            foreach (AnimationClip clip in clips)
            {
                AnimatorState state = stateMachine.AddState(clip.name);
                state.motion = clip;
                state.writeDefaultValues = true;

                if (clip.name == $"{statePrefix}_Idle_Down")
                {
                    stateMachine.defaultState = state;
                }
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        private static AnimationClip CreateSpriteClip(string name, Sprite[] frames, string folder, bool loop)
        {
            string path = $"{folder}/{name}.anim";
            AssetDatabase.DeleteAsset(path);

            AnimationClip clip = new AnimationClip
            {
                name = name,
                frameRate = 5f,
                wrapMode = loop ? WrapMode.Loop : WrapMode.Once
            };

            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / clip.frameRate,
                    value = frames[i]
                };
            }

            EditorCurveBinding spriteBinding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static void ConfigurePrefab(string prefabPath, RuntimeAnimatorController controller, Sprite defaultSprite, string statePrefix, int sortingOrder)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                ConfigureCharacterObject(root, controller, defaultSprite, statePrefix, sortingOrder);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ConfigureSceneInstances(RuntimeAnimatorController playerController, RuntimeAnimatorController enemyController, Sprite playerSprite, Sprite enemySprite)
        {
            Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            foreach (PlayerController player in UnityEngine.Object.FindObjectsByType<PlayerController>(FindObjectsInactive.Include))
            {
                RevertAddedVisualOverrides(player.gameObject);
                ConfigureCharacterObject(player.gameObject, playerController, playerSprite, "Player", 5);
                PrefabUtility.RecordPrefabInstancePropertyModifications(player.gameObject);
            }

            foreach (EnemyController enemy in UnityEngine.Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Include))
            {
                RevertAddedVisualOverrides(enemy.gameObject);
                ConfigureCharacterObject(enemy.gameObject, enemyController, enemySprite, "Enemy", 4);
                PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.gameObject);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void RevertAddedVisualOverrides(GameObject root)
        {
            RevertAddedComponents(root.GetComponentsInChildren<Animator>(true));
            RevertAddedComponents(root.GetComponentsInChildren<SpriteRenderer>(true));
        }

        private static void RevertAddedComponents<T>(T[] components) where T : Component
        {
            foreach (T component in components)
            {
                if (component != null && PrefabUtility.IsAddedComponentOverride(component))
                {
                    PrefabUtility.RevertAddedComponent(component, InteractionMode.AutomatedAction);
                }
            }
        }

        private static void ConfigureCharacterObject(GameObject root, RuntimeAnimatorController controller, Sprite defaultSprite, string statePrefix, int sortingOrder)
        {
            RemoveComponents(root.GetComponents<SpriteRenderer>());
            RemoveComponents(root.GetComponents<Animator>());

            Transform visual = root.transform.Find("PixelVisual");
            if (visual == null)
            {
                GameObject visualObject = new GameObject("PixelVisual");
                visualObject.transform.SetParent(root.transform, false);
                visual = visualObject.transform;
            }

            visual.localPosition = Vector3.zero;
            visual.localRotation = Quaternion.identity;
            visual.localScale = Vector3.one;

            SpriteRenderer renderer = KeepOneComponent(visual.GetComponents<SpriteRenderer>());
            if (renderer == null)
            {
                renderer = visual.gameObject.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = defaultSprite;
            renderer.sortingOrder = sortingOrder;

            Animator animator = KeepOneComponent(visual.GetComponents<Animator>());
            if (animator == null)
            {
                animator = visual.gameObject.AddComponent<Animator>();
            }

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.Normal;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            DirectionalSpriteAnimator directional = root.GetComponent<DirectionalSpriteAnimator>();
            if (directional == null)
            {
                directional = root.AddComponent<DirectionalSpriteAnimator>();
            }

            directional.animator = animator;
            directional.statePrefix = statePrefix;
            directional.defaultDirection = Vector2.down;

            SimplePixelBobAnimator bob = root.GetComponent<SimplePixelBobAnimator>();
            if (bob != null)
            {
                bob.visualRoot = visual;
            }

            PlayerController player = root.GetComponent<PlayerController>();
            if (player != null)
            {
                player.spriteRenderer = renderer;
            }

            EnemyController enemy = root.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.spriteRenderer = renderer;
            }

            EditorUtility.SetDirty(root);
        }

        private static T KeepOneComponent<T>(T[] components) where T : Component
        {
            if (components.Length == 0)
            {
                return null;
            }

            T kept = components.FirstOrDefault(component => PrefabUtility.GetCorrespondingObjectFromSource(component) != null)
                ?? components[0];

            foreach (T component in components)
            {
                if (component != kept)
                {
                    UnityEngine.Object.DestroyImmediate(component, true);
                }
            }

            return kept;
        }

        private static void RemoveComponents<T>(T[] components) where T : Component
        {
            foreach (T component in components)
            {
                UnityEngine.Object.DestroyImmediate(component, true);
            }
        }
    }
}
