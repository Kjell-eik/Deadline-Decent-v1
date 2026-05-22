using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeadlineDescent.EditorTools
{
    public static class DeadlineDescentProjectGenerator
    {
        private const string Root = "Assets/DeadlineDescent";
        private const string SpriteFolder = Root + "/Sprites";
        private const string AudioFolder = Root + "/Audio";
        private const string PrefabFolder = Root + "/Prefabs";
        private const string SceneFolder = Root + "/Scenes";
        private const string FigureFolder = Root + "/Documentation/Figures";

        private const string PlayerPrefabPath = PrefabFolder + "/StudentPlayer.prefab";
        private const string EnemyPrefabPath = PrefabFolder + "/ProfessorEnemy.prefab";
        private const string ProjectilePrefabPath = PrefabFolder + "/PlayerProjectile.prefab";
        private const string DoorPrefabPath = PrefabFolder + "/Door.prefab";

        [MenuItem("Deadline Descent/Generate Full Project")]
        public static void GenerateAll()
        {
            EnsureFolders();
            PlayerSettings.companyName = "CSE360";
            PlayerSettings.productName = "Deadline Descent";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.stefanjahren.deadlinedescent");

            CreateSpriteAssets();
            CreateAudioAssets();
            CreateFigureAssets();
            CreatePrefabs();
            CreateMainMenuScene();
            CreateGameScene();
            ConfigureBuildScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Deadline Descent project generation complete.");
        }

        [MenuItem("Deadline Descent/Export Final Package")]
        public static void ExportFinalPackage()
        {
            const string exportFolder = "Exports";
            if (!Directory.Exists(exportFolder))
            {
                Directory.CreateDirectory(exportFolder);
            }

            AssetDatabase.ExportPackage(
                Root,
                exportFolder + "/DeadlineDescent_Final.unitypackage",
                ExportPackageOptions.Recurse);
            Debug.Log("Deadline Descent Unity package exported.");
        }

        private static void EnsureFolders()
        {
            string[] folders =
            {
                Root,
                Root + "/Scripts",
                Root + "/Scripts/Core",
                Root + "/Scripts/Player",
                Root + "/Scripts/Combat",
                Root + "/Scripts/Enemies",
                Root + "/Scripts/Rooms",
                Root + "/Scripts/Feedback",
                Root + "/Editor",
                SpriteFolder,
                AudioFolder,
                PrefabFolder,
                SceneFolder,
                Root + "/UI",
                Root + "/Documentation",
                FigureFolder
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = Path.GetDirectoryName(folder)?.Replace("\\", "/");
                    string name = Path.GetFileName(folder);
                    AssetDatabase.CreateFolder(parent ?? "Assets", name);
                }
            }
        }

        private static void CreateSpriteAssets()
        {
            SaveSpriteTexture("Player_Student.png", 128, 128, texture =>
            {
                Clear(texture, Color.clear);
                DrawRect(texture, 42, 28, 44, 44, new Color(0.10f, 0.22f, 0.48f, 1f));
                DrawRect(texture, 36, 42, 56, 26, new Color(0.12f, 0.34f, 0.72f, 1f));
                DrawRect(texture, 48, 68, 34, 26, new Color(0.92f, 0.62f, 0.48f, 1f));
                DrawRect(texture, 42, 88, 46, 20, new Color(0.88f, 0.66f, 0.22f, 1f));
                DrawRect(texture, 32, 96, 66, 14, new Color(0.62f, 0.42f, 0.12f, 1f));
                DrawRect(texture, 72, 76, 8, 8, new Color(0.62f, 0.95f, 0.98f, 1f));
                DrawRect(texture, 38, 20, 14, 22, new Color(0.88f, 0.55f, 0.40f, 1f));
                DrawRect(texture, 76, 20, 14, 22, new Color(0.88f, 0.55f, 0.40f, 1f));
                DrawRect(texture, 34, 12, 20, 10, new Color(0.12f, 0.09f, 0.08f, 1f));
                DrawRect(texture, 74, 12, 20, 10, new Color(0.12f, 0.09f, 0.08f, 1f));
                DrawRect(texture, 38, 48, 12, 22, new Color(0.92f, 0.62f, 0.48f, 1f));
                DrawRect(texture, 78, 48, 12, 22, new Color(0.92f, 0.62f, 0.48f, 1f));
            });

            SaveSpriteTexture("Enemy_Professor.png", 128, 128, texture =>
            {
                Clear(texture, Color.clear);
                DrawRect(texture, 34, 26, 60, 56, new Color(0.18f, 0.06f, 0.25f, 1f));
                DrawRect(texture, 42, 42, 44, 34, new Color(0.36f, 0.10f, 0.48f, 1f));
                DrawRect(texture, 48, 72, 32, 24, new Color(0.75f, 0.50f, 0.44f, 1f));
                DrawRect(texture, 26, 96, 76, 10, new Color(0.09f, 0.04f, 0.13f, 1f));
                DrawRect(texture, 44, 106, 42, 10, new Color(0.12f, 0.05f, 0.17f, 1f));
                DrawRect(texture, 50, 116, 30, 8, new Color(0.16f, 0.07f, 0.21f, 1f));
                DrawRect(texture, 70, 80, 8, 8, new Color(0.56f, 0.95f, 0.90f, 1f));
                DrawRect(texture, 36, 18, 18, 14, new Color(0.12f, 0.04f, 0.18f, 1f));
                DrawRect(texture, 76, 18, 18, 14, new Color(0.12f, 0.04f, 0.18f, 1f));
                DrawRect(texture, 92, 48, 8, 54, new Color(0.55f, 0.35f, 0.14f, 1f));
                DrawRect(texture, 86, 96, 20, 8, new Color(0.95f, 0.78f, 0.18f, 1f));
                DrawRect(texture, 50, 38, 28, 6, new Color(0.95f, 0.78f, 0.18f, 1f));
            });

            SaveSpriteTexture("Projectile_Note.png", 64, 32, texture =>
            {
                Clear(texture, Color.clear);
                DrawRect(texture, 5, 8, 44, 16, new Color(0.10f, 0.07f, 0.02f, 1f));
                DrawRect(texture, 9, 10, 36, 12, new Color(1f, 0.92f, 0.18f, 1f));
                DrawRect(texture, 45, 12, 12, 8, new Color(1f, 0.55f, 0.02f, 1f));
                DrawRect(texture, 13, 13, 22, 2, new Color(0.38f, 0.25f, 0.04f, 1f));
                DrawRect(texture, 13, 18, 18, 2, new Color(0.38f, 0.25f, 0.04f, 1f));
            });

            SaveSpriteTexture("Door.png", 128, 160, texture =>
            {
                Clear(texture, Color.clear);
                DrawRect(texture, 20, 8, 88, 144, new Color(0.10f, 0.08f, 0.06f, 1f));
                DrawRect(texture, 32, 20, 64, 120, new Color(0.72f, 0.60f, 0.38f, 1f));
                DrawRect(texture, 42, 34, 44, 34, new Color(0.20f, 0.16f, 0.12f, 1f));
                DrawRect(texture, 48, 44, 32, 16, new Color(0.95f, 0.78f, 0.12f, 1f));
                DrawRect(texture, 54, 60, 20, 12, new Color(0.95f, 0.78f, 0.12f, 1f));
                DrawRect(texture, 78, 80, 8, 8, new Color(0.04f, 0.04f, 0.04f, 1f));
                DrawRect(texture, 26, 142, 76, 8, new Color(0.18f, 0.12f, 0.08f, 1f));
            });

            SaveSpriteTexture("Wall_Block.png", 64, 64, texture =>
            {
                Clear(texture, new Color(0.26f, 0.28f, 0.31f, 1f));
                DrawRect(texture, 0, 0, 64, 4, new Color(0.13f, 0.14f, 0.16f, 1f));
                DrawRect(texture, 0, 30, 64, 4, new Color(0.15f, 0.16f, 0.18f, 1f));
                DrawRect(texture, 0, 60, 64, 4, new Color(0.13f, 0.14f, 0.16f, 1f));
                DrawRect(texture, 30, 0, 4, 30, new Color(0.15f, 0.16f, 0.18f, 1f));
                DrawRect(texture, 12, 34, 4, 30, new Color(0.15f, 0.16f, 0.18f, 1f));
                DrawRect(texture, 46, 34, 4, 30, new Color(0.15f, 0.16f, 0.18f, 1f));
                DrawRect(texture, 4, 4, 24, 22, new Color(0.31f, 0.33f, 0.36f, 1f));
                DrawRect(texture, 36, 36, 22, 20, new Color(0.31f, 0.33f, 0.36f, 1f));
            });

            SaveSpriteTexture("Floor_Cafeteria.png", 64, 64, texture =>
            {
                Clear(texture, new Color(0.61f, 0.72f, 0.58f, 1f));
                Color grout = new Color(0.46f, 0.56f, 0.45f, 1f);
                DrawRect(texture, 0, 0, 64, 2, grout);
                DrawRect(texture, 0, 31, 64, 2, grout);
                DrawRect(texture, 0, 62, 64, 2, grout);
                DrawRect(texture, 0, 0, 2, 64, grout);
                DrawRect(texture, 31, 0, 2, 64, grout);
                DrawRect(texture, 62, 0, 2, 64, grout);
                DrawRect(texture, 8, 8, 8, 8, new Color(0.69f, 0.79f, 0.64f, 1f));
                DrawRect(texture, 40, 42, 10, 10, new Color(0.54f, 0.66f, 0.52f, 1f));
                DrawRect(texture, 12, 44, 14, 4, new Color(0.86f, 0.78f, 0.42f, 1f));
            });

            SaveSpriteTexture("Floor_Lecture.png", 64, 64, texture =>
            {
                Clear(texture, new Color(0.52f, 0.61f, 0.77f, 1f));
                Color grout = new Color(0.39f, 0.47f, 0.63f, 1f);
                DrawRect(texture, 0, 0, 64, 2, grout);
                DrawRect(texture, 0, 31, 64, 2, grout);
                DrawRect(texture, 0, 62, 64, 2, grout);
                DrawRect(texture, 0, 0, 2, 64, grout);
                DrawRect(texture, 31, 0, 2, 64, grout);
                DrawRect(texture, 62, 0, 2, 64, grout);
                DrawRect(texture, 6, 46, 22, 4, new Color(0.62f, 0.70f, 0.85f, 1f));
                DrawRect(texture, 36, 16, 22, 4, new Color(0.62f, 0.70f, 0.85f, 1f));
                DrawRect(texture, 14, 14, 8, 8, new Color(0.45f, 0.54f, 0.70f, 1f));
            });

            SaveSpriteTexture("Table_Desk.png", 96, 64, texture =>
            {
                Clear(texture, Color.clear);
                DrawRect(texture, 4, 6, 88, 50, new Color(0.20f, 0.12f, 0.07f, 1f));
                DrawRect(texture, 8, 10, 80, 42, new Color(0.45f, 0.28f, 0.14f, 1f));
                DrawRect(texture, 16, 18, 64, 24, new Color(0.64f, 0.45f, 0.24f, 1f));
                DrawRect(texture, 18, 46, 12, 8, new Color(0.25f, 0.15f, 0.08f, 1f));
                DrawRect(texture, 66, 46, 12, 8, new Color(0.25f, 0.15f, 0.08f, 1f));
                DrawRect(texture, 24, 22, 18, 4, new Color(0.83f, 0.74f, 0.44f, 1f));
                DrawRect(texture, 50, 30, 20, 4, new Color(0.83f, 0.74f, 0.44f, 1f));
            });
        }

        private static void CreateAudioAssets()
        {
            WriteToneWav(AudioFolder + "/Shoot.wav", 880f, 0.08f, 0.28f);
            WriteToneWav(AudioFolder + "/EnemyHit.wav", 520f, 0.08f, 0.28f);
            WriteToneWav(AudioFolder + "/PlayerHit.wav", 180f, 0.16f, 0.34f);
            WriteToneWav(AudioFolder + "/EnemyDefeated.wav", 660f, 0.18f, 0.30f);
            WriteToneWav(AudioFolder + "/DoorUnlock.wav", 740f, 0.20f, 0.24f);
            WriteToneWav(AudioFolder + "/Win.wav", 940f, 0.28f, 0.24f);
            WriteToneWav(AudioFolder + "/GameOver.wav", 120f, 0.35f, 0.30f);
            WriteToneWav(AudioFolder + "/BackgroundLoop.wav", 220f, 4.00f, 0.05f);
            AssetDatabase.Refresh();
        }

        private static void CreateFigureAssets()
        {
            WriteSvg("CoreLoop.svg",
                "Decision", "Move / Shoot", "System Update", "Feedback",
                "Observe room, choose action, resolve movement, enemies, projectiles, health, and doors.");

            WriteSvg("StateFlow.svg",
                "Main Menu", "Playing", "Game Over", "Win",
                "Space starts, health reaching 0 loses, final exit wins, R restarts.");

            WriteSvg("RoomProgression.svg",
                "Cafeteria", "Unlocked Door", "Lecture Room", "Final Exit",
                "Clear each room before the next door becomes available.");
        }

        private static void CreatePrefabs()
        {
            Sprite playerSprite = LoadSprite("Player_Student.png");
            Sprite enemySprite = LoadSprite("Enemy_Professor.png");
            Sprite projectileSprite = LoadSprite("Projectile_Note.png");
            Sprite doorSprite = LoadSprite("Door.png");

            GameObject projectileObject = new GameObject("PlayerProjectile");
            SpriteRenderer projectileRenderer = projectileObject.AddComponent<SpriteRenderer>();
            projectileRenderer.sprite = projectileSprite;
            projectileRenderer.sortingOrder = 10;
            Rigidbody2D projectileBody = projectileObject.AddComponent<Rigidbody2D>();
            projectileBody.bodyType = RigidbodyType2D.Kinematic;
            projectileBody.gravityScale = 0f;
            CircleCollider2D projectileCollider = projectileObject.AddComponent<CircleCollider2D>();
            projectileCollider.isTrigger = true;
            projectileCollider.radius = 0.16f;
            Projectile projectile = projectileObject.AddComponent<Projectile>();
            projectile.speed = 8f;
            projectile.damage = 1;
            projectile.lifetime = 2f;
            SavePrefab(projectileObject, ProjectilePrefabPath);

            Projectile projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePrefabPath).GetComponent<Projectile>();

            GameObject playerObject = new GameObject("StudentPlayer");
            playerObject.tag = "Player";
            GameObject playerVisual = new GameObject("PixelVisual");
            playerVisual.transform.SetParent(playerObject.transform);
            playerVisual.transform.localPosition = Vector3.zero;
            SpriteRenderer playerRenderer = playerVisual.AddComponent<SpriteRenderer>();
            playerRenderer.sprite = playerSprite;
            playerRenderer.sortingOrder = 5;
            SimplePixelBobAnimator playerAnimator = playerObject.AddComponent<SimplePixelBobAnimator>();
            playerAnimator.visualRoot = playerVisual.transform;
            playerAnimator.idleBobAmount = 0.018f;
            playerAnimator.walkBobAmount = 0.052f;
            playerAnimator.idleFrequency = 2.6f;
            playerAnimator.walkFrequency = 8.5f;
            Rigidbody2D playerBody = playerObject.AddComponent<Rigidbody2D>();
            playerBody.gravityScale = 0f;
            playerBody.freezeRotation = true;
            playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            CircleCollider2D playerCollider = playerObject.AddComponent<CircleCollider2D>();
            playerCollider.radius = 0.38f;
            PlayerController playerController = playerObject.AddComponent<PlayerController>();
            playerController.speed = 5f;
            playerController.spriteRenderer = playerRenderer;
            PlayerShooting shooting = playerObject.AddComponent<PlayerShooting>();
            shooting.projectilePrefab = projectilePrefab;
            shooting.playerController = playerController;
            GameObject firePoint = new GameObject("FirePoint");
            firePoint.transform.SetParent(playerObject.transform);
            firePoint.transform.localPosition = new Vector3(0.55f, 0f, 0f);
            shooting.firePoint = firePoint.transform;
            SavePrefab(playerObject, PlayerPrefabPath);

            GameObject enemyObject = new GameObject("ProfessorEnemy");
            GameObject enemyVisual = new GameObject("PixelVisual");
            enemyVisual.transform.SetParent(enemyObject.transform);
            enemyVisual.transform.localPosition = Vector3.zero;
            SpriteRenderer enemyRenderer = enemyVisual.AddComponent<SpriteRenderer>();
            enemyRenderer.sprite = enemySprite;
            enemyRenderer.sortingOrder = 4;
            SimplePixelBobAnimator enemyAnimator = enemyObject.AddComponent<SimplePixelBobAnimator>();
            enemyAnimator.visualRoot = enemyVisual.transform;
            enemyAnimator.alwaysFloat = true;
            enemyAnimator.idleBobAmount = 0.035f;
            enemyAnimator.walkBobAmount = 0.045f;
            enemyAnimator.idleFrequency = 3f;
            enemyAnimator.walkFrequency = 4f;
            Rigidbody2D enemyBody = enemyObject.AddComponent<Rigidbody2D>();
            enemyBody.gravityScale = 0f;
            enemyBody.freezeRotation = true;
            enemyBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            CircleCollider2D enemyCollider = enemyObject.AddComponent<CircleCollider2D>();
            enemyCollider.radius = 0.40f;
            EnemyController enemy = enemyObject.AddComponent<EnemyController>();
            enemy.maxHealth = 2;
            enemy.speed = 2f;
            enemy.spriteRenderer = enemyRenderer;
            SavePrefab(enemyObject, EnemyPrefabPath);

            GameObject doorObject = new GameObject("Door");
            SpriteRenderer doorRenderer = doorObject.AddComponent<SpriteRenderer>();
            doorRenderer.sprite = doorSprite;
            doorRenderer.sortingOrder = 3;
            BoxCollider2D doorCollider = doorObject.AddComponent<BoxCollider2D>();
            doorCollider.isTrigger = true;
            doorCollider.size = new Vector2(1.1f, 1.4f);
            DoorController doorController = doorObject.AddComponent<DoorController>();
            doorController.lockedColor = new Color(0.95f, 0.05f, 0.08f, 1f);
            doorController.unlockedColor = new Color(0.05f, 0.95f, 0.22f, 1f);
            SavePrefab(doorObject, DoorPrefabPath);
        }

        private static void CreateMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "MainMenu";

            Camera camera = CreateCamera("Main Camera", new Vector3(0f, 0f, -10f), 5f, new Color(0.08f, 0.1f, 0.15f, 1f));
            camera.gameObject.AddComponent<AudioListener>();
            GameObject controllerObject = new GameObject("MenuController");
            MenuController controller = controllerObject.AddComponent<MenuController>();

            Canvas canvas = CreateCanvas("MenuCanvas");
            CreateText(canvas.transform, "TitleText", "DEADLINE DESCENT", 54, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.74f), new Vector2(0.5f, 0.74f), new Vector2(860f, 96f), Color.white);
            CreateText(canvas.transform, "SubtitleText", "Goal: clear the cafeteria and lecture room before your health reaches 0.", 24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(1000f, 64f), new Color(0.88f, 0.94f, 1f, 1f));
            CreateText(canvas.transform, "ControlsText", "Move: WASD / Arrow Keys    Shoot: Space / Left Mouse    Doors unlock after all professors are defeated    Restart: R", 18, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.23f), new Vector2(0.5f, 0.23f), new Vector2(1120f, 72f), new Color(0.86f, 0.88f, 0.9f, 1f));

            Button startButton = CreateButton(canvas.transform, "StartButton", "Start", new Vector2(0.5f, 0.45f), new Vector2(220f, 58f), new Color(0.16f, 0.55f, 0.36f, 1f));
            UnityEventTools.AddPersistentListener(startButton.onClick, controller.StartGame);

            Button exitButton = CreateButton(canvas.transform, "ExitButton", "Exit", new Vector2(0.5f, 0.35f), new Vector2(220f, 50f), new Color(0.48f, 0.17f, 0.19f, 1f));
            UnityEventTools.AddPersistentListener(exitButton.onClick, controller.ExitGame);

            CreateEventSystem();
            EditorSceneManager.SaveScene(scene, SceneFolder + "/MainMenu.unity");
        }

        private static void CreateGameScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "GameScene";

            Camera camera = CreateCamera("Main Camera", new Vector3(0f, 0f, -10f), 5f, new Color(0.12f, 0.14f, 0.18f, 1f));
            camera.gameObject.AddComponent<AudioListener>();

            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerObject.name = "StudentPlayer";
            playerObject.transform.position = new Vector3(-5.8f, 0f, 0f);
            PlayerController player = playerObject.GetComponent<PlayerController>();

            CameraController cameraController = camera.gameObject.AddComponent<CameraController>();
            cameraController.target = playerObject.transform;

            AudioManager audioManager = CreateAudioManager();
            UIManager uiManager = CreateGameplayUi();

            GameObject gameManagerObject = new GameObject("GameManager");
            GameManager gameManager = gameManagerObject.AddComponent<GameManager>();
            gameManager.maxHealth = 3;
            gameManager.uiManager = uiManager;
            gameManager.audioManager = audioManager;
            gameManager.player = player;
            gameManager.cameraController = cameraController;

            RoomManager cafeteria = CreateRoom(
                "Room 1 - Cafeteria",
                new Vector2(0f, 0f),
                LoadSprite("Floor_Cafeteria.png"),
                "Defeat every professor in the cafeteria",
                "Room clear - enter the green lecture door",
                false);
            cafeteria.roomClearMessage = "Cafeteria clear! The lecture door is unlocked.";

            RoomManager lecture = CreateRoom(
                "Room 2 - Lecture Hall",
                new Vector2(22f, 0f),
                LoadSprite("Floor_Lecture.png"),
                "Defeat every professor in the lecture hall",
                "Room clear - enter the green final exit",
                true);
            lecture.roomClearMessage = "Lecture hall clear! The final exit is unlocked.";

            DoorController cafeteriaDoor = CreateDoor("Door_To_Lecture", new Vector2(6.9f, 0f), cafeteria.transform, cafeteria, lecture, false, lecture.playerSpawnPosition);
            DoorController finalDoor = CreateDoor("Final_Exit", new Vector2(28.9f, 0f), lecture.transform, lecture, null, true, Vector2.zero);

            EnemyController[] roomOneEnemies =
            {
                CreateEnemy(enemyPrefab, cafeteria.transform, "Professor_Cafeteria_A", new Vector2(2.0f, 1.4f), 2.0f),
                CreateEnemy(enemyPrefab, cafeteria.transform, "Professor_Cafeteria_B", new Vector2(2.5f, -1.5f), 2.0f)
            };

            EnemyController[] roomTwoEnemies =
            {
                CreateEnemy(enemyPrefab, lecture.transform, "Professor_Lecture_A", new Vector2(22f, 2.1f), 2.35f),
                CreateEnemy(enemyPrefab, lecture.transform, "Professor_Lecture_B", new Vector2(25f, -1.8f), 2.35f),
                CreateEnemy(enemyPrefab, lecture.transform, "Professor_Lecture_C", new Vector2(19f, -1.4f), 2.35f)
            };

            CreateProp("Cafeteria_Cover_Table_A", cafeteria.transform, new Vector2(-2.6f, 1.6f), new Vector2(1.55f, 0.85f));
            CreateProp("Cafeteria_Cover_Table_B", cafeteria.transform, new Vector2(2.5f, -1.6f), new Vector2(1.55f, 0.85f));
            CreateProp("Lecture_Cover_Desk_A", lecture.transform, new Vector2(20.3f, 1.6f), new Vector2(1.55f, 0.80f));
            CreateProp("Lecture_Cover_Desk_B", lecture.transform, new Vector2(24.4f, -1.6f), new Vector2(1.55f, 0.80f));
            CreateRoomLabel(cafeteria.transform, "CAFETERIA", new Vector2(0f, 3.7f), new Color(0.10f, 0.25f, 0.12f, 1f));
            CreateRoomLabel(lecture.transform, "LECTURE HALL", new Vector2(22f, 3.7f), new Color(0.08f, 0.16f, 0.36f, 1f));

            cafeteria.doors = new[] { cafeteriaDoor };
            cafeteria.enemies = roomOneEnemies;
            lecture.doors = new[] { finalDoor };
            lecture.enemies = roomTwoEnemies;
            gameManager.startingRoom = cafeteria;

            lecture.gameObject.SetActive(false);

            CreateEventSystem();
            EditorSceneManager.SaveScene(scene, SceneFolder + "/GameScene.unity");
        }

        private static RoomManager CreateRoom(string name, Vector2 center, Sprite floorSprite, string clearObjective, string unlockedObjective, bool finalRoom)
        {
            GameObject roomObject = new GameObject(name);
            roomObject.transform.position = center;

            RoomManager room = roomObject.AddComponent<RoomManager>();
            room.roomName = name;
            room.clearObjective = clearObjective;
            room.unlockedObjective = unlockedObjective;
            room.isFinalRoom = finalRoom;
            room.playerSpawnPosition = center + new Vector2(-5.9f, 0f);
            room.playerBoundsCenter = center;
            room.playerBoundsSize = new Vector2(14.0f, 7.2f);
            room.cameraBoundsCenter = center;
            room.cameraBoundsSize = new Vector2(16f, 9f);

            GameObject floor = new GameObject("Floor");
            floor.transform.SetParent(roomObject.transform);
            floor.transform.position = center;
            SpriteRenderer floorRenderer = floor.AddComponent<SpriteRenderer>();
            floorRenderer.sprite = floorSprite;
            floorRenderer.drawMode = SpriteDrawMode.Tiled;
            floorRenderer.size = new Vector2(16f, 9f);
            floorRenderer.sortingOrder = -10;

            CreateWall("Wall_North", roomObject.transform, center + new Vector2(0f, 4.8f), new Vector2(17.0f, 0.65f));
            CreateWall("Wall_South", roomObject.transform, center + new Vector2(0f, -4.8f), new Vector2(17.0f, 0.65f));
            CreateWall("Wall_West", roomObject.transform, center + new Vector2(-8.5f, 0f), new Vector2(0.65f, 9.6f));
            CreateWall("Wall_East", roomObject.transform, center + new Vector2(8.5f, 0f), new Vector2(0.65f, 9.6f));
            CreateWall("Wall_Corner_NW", roomObject.transform, center + new Vector2(-8.5f, 4.8f), new Vector2(0.75f, 0.75f));
            CreateWall("Wall_Corner_NE", roomObject.transform, center + new Vector2(8.5f, 4.8f), new Vector2(0.75f, 0.75f));
            CreateWall("Wall_Corner_SW", roomObject.transform, center + new Vector2(-8.5f, -4.8f), new Vector2(0.75f, 0.75f));
            CreateWall("Wall_Corner_SE", roomObject.transform, center + new Vector2(8.5f, -4.8f), new Vector2(0.75f, 0.75f));

            return room;
        }

        private static DoorController CreateDoor(string name, Vector2 position, Transform parent, RoomManager sourceRoom, RoomManager targetRoom, bool finalExit, Vector2 targetSpawn)
        {
            GameObject doorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
            GameObject doorObject = (GameObject)PrefabUtility.InstantiatePrefab(doorPrefab);
            doorObject.name = name;
            doorObject.transform.SetParent(parent);
            doorObject.transform.position = position;
            DoorController door = doorObject.GetComponent<DoorController>();
            door.sourceRoom = sourceRoom;
            door.targetRoom = targetRoom;
            door.finalExit = finalExit;
            door.startsLocked = true;
            door.targetSpawnPosition = targetSpawn;
            door.SetLocked(true);
            return door;
        }

        private static EnemyController CreateEnemy(GameObject enemyPrefab, Transform parent, string name, Vector2 position, float speed)
        {
            GameObject enemyObject = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab);
            enemyObject.name = name;
            enemyObject.transform.SetParent(parent);
            enemyObject.transform.position = position;
            EnemyController enemy = enemyObject.GetComponent<EnemyController>();
            enemy.speed = speed;
            enemy.maxHealth = 2;
            return enemy;
        }

        private static void CreateWall(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent);
            wall.transform.position = position;
            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("Wall_Block.png");
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.sortingOrder = 1;
            BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
            collider.size = size;
        }

        private static void CreateProp(string name, Transform parent, Vector2 position, Vector2 size)
        {
            GameObject prop = new GameObject(name);
            prop.transform.SetParent(parent);
            prop.transform.position = position;
            SpriteRenderer renderer = prop.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite("Table_Desk.png");
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.sortingOrder = 2;
            BoxCollider2D collider = prop.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(size.x * 0.92f, size.y * 0.78f);
            collider.offset = new Vector2(0f, -size.y * 0.04f);
        }

        private static void CreateRoomLabel(Transform parent, string label, Vector2 position, Color color)
        {
            GameObject labelObject = new GameObject("Room_Label_" + label.Replace(" ", "_"));
            labelObject.transform.SetParent(parent);
            labelObject.transform.position = new Vector3(position.x, position.y, 0f);
            TextMesh textMesh = labelObject.AddComponent<TextMesh>();
            textMesh.text = label;
            textMesh.fontSize = 36;
            textMesh.characterSize = 0.08f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = color;

            MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
            renderer.sortingOrder = -2;
        }

        private static AudioManager CreateAudioManager()
        {
            GameObject audioObject = new GameObject("AudioManager");
            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = 0.55f;
            AudioSource musicSource = audioObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = 0.12f;
            AudioManager manager = audioObject.AddComponent<AudioManager>();
            manager.audioSource = source;
            manager.musicSource = musicSource;
            manager.shootClip = LoadAudio("Shoot.wav");
            manager.enemyHitClip = LoadAudio("EnemyHit.wav");
            manager.playerHitClip = LoadAudio("PlayerHit.wav");
            manager.enemyDefeatedClip = LoadAudio("EnemyDefeated.wav");
            manager.doorUnlockClip = LoadAudio("DoorUnlock.wav");
            manager.winClip = LoadAudio("Win.wav");
            manager.gameOverClip = LoadAudio("GameOver.wav");
            manager.backgroundMusicClip = LoadAudio("BackgroundLoop.wav");
            manager.backgroundMusicVolume = 0.12f;
            return manager;
        }

        private static UIManager CreateGameplayUi()
        {
            Canvas canvas = CreateCanvas("GameCanvas");
            GameObject hud = CreatePanel(canvas.transform, "HUDPanel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(520f, 120f), new Vector2(275f, -72f), new Color(0f, 0f, 0f, 0.58f));
            Text health = CreateText(hud.transform, "HealthText", "Health: 3 / 3", 24, TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(460f, 40f), Color.white);
            health.rectTransform.anchoredPosition = new Vector2(18f, -26f);
            Text objective = CreateText(hud.transform, "ObjectiveText", "Objective: Defeat every professor", 19, TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(480f, 56f), new Color(0.92f, 0.96f, 1f, 1f));
            objective.rectTransform.anchoredPosition = new Vector2(18f, -78f);

            GameObject feedbackPanel = CreatePanel(canvas.transform, "FeedbackPanel", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(720f, 58f), new Vector2(0f, -56f), new Color(0.06f, 0.09f, 0.12f, 0.82f));
            Text feedback = CreateText(feedbackPanel.transform, "FeedbackText", "Goal: clear both rooms and survive.", 21, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, new Color(1f, 0.92f, 0.58f, 1f));
            feedback.rectTransform.offsetMin = Vector2.zero;
            feedback.rectTransform.offsetMax = Vector2.zero;
            feedbackPanel.SetActive(false);

            GameObject messagePanel = CreatePanel(canvas.transform, "MessagePanel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560f, 280f), Vector2.zero, new Color(0.03f, 0.04f, 0.06f, 0.88f));
            Text title = CreateText(messagePanel.transform, "MessageTitleText", "Game Over", 38, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.76f), new Vector2(0.5f, 0.76f), new Vector2(500f, 60f), Color.white);
            Text body = CreateText(messagePanel.transform, "MessageBodyText", "Press R or click Restart", 20, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f), new Vector2(500f, 90f), new Color(0.88f, 0.92f, 0.96f, 1f));
            Button restart = CreateButton(messagePanel.transform, "RestartButton", "Restart", new Vector2(0.35f, 0.22f), new Vector2(180f, 48f), new Color(0.16f, 0.55f, 0.36f, 1f));
            Button menu = CreateButton(messagePanel.transform, "MenuButton", "Menu", new Vector2(0.65f, 0.22f), new Vector2(180f, 48f), new Color(0.22f, 0.31f, 0.48f, 1f));
            messagePanel.SetActive(false);

            GameObject uiObject = new GameObject("UIManager");
            UIManager ui = uiObject.AddComponent<UIManager>();
            ui.hudPanel = hud;
            ui.messagePanel = messagePanel;
            ui.healthText = health;
            ui.objectiveText = objective;
            ui.feedbackPanel = feedbackPanel;
            ui.feedbackText = feedback;
            ui.messageTitleText = title;
            ui.messageBodyText = body;
            ui.restartButton = restart;
            ui.menuButton = menu;
            return ui;
        }

        private static Camera CreateCamera(string name, Vector3 position, float size, Color background)
        {
            GameObject cameraObject = new GameObject(name);
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = position;
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = size;
            camera.backgroundColor = background;
            return camera;
        }

        private static Canvas CreateCanvas(string name)
        {
            GameObject canvasObject = new GameObject(name);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Vector2 anchoredPosition, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
            Image image = panel.AddComponent<Image>();
            image.color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor alignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Color color)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            Text text = textObject.AddComponent<Text>();
            text.text = value;
            text.font = GetFont();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            RectTransform rect = text.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.AddComponent<Image>();
            image.color = color;
            Button button = buttonObject.AddComponent<Button>();
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;

            Text text = CreateText(buttonObject.transform, "Text", label, 22, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Color.white);
            text.rectTransform.offsetMin = Vector2.zero;
            text.rectTransform.offsetMax = Vector2.zero;
            return button;
        }

        private static void CreateEventSystem()
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static Font GetFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }

        private static Sprite LoadSprite(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + "/" + fileName);
        }

        private static AudioClip LoadAudio(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/" + fileName);
        }

        private static void SavePrefab(GameObject gameObject, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(gameObject, path);
            UnityEngine.Object.DestroyImmediate(gameObject);
        }

        private static void ConfigureBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SceneFolder + "/MainMenu.unity", true),
                new EditorBuildSettingsScene(SceneFolder + "/GameScene.unity", true)
            };
        }

        private static void SaveSpriteTexture(string fileName, int width, int height, Action<Texture2D> draw)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            draw(texture);
            texture.Apply();

            string path = SpriteFolder + "/" + fileName;
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);

            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static void Clear(Texture2D texture, Color color)
        {
            Color[] pixels = new Color[texture.width * texture.height];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
        }

        private static void DrawRect(Texture2D texture, int x, int y, int width, int height, Color color)
        {
            for (int px = Mathf.Max(0, x); px < Mathf.Min(texture.width, x + width); px++)
            {
                for (int py = Mathf.Max(0, y); py < Mathf.Min(texture.height, y + height); py++)
                {
                    texture.SetPixel(px, py, color);
                }
            }
        }

        private static void DrawCircle(Texture2D texture, int centerX, int centerY, int radius, Color color)
        {
            int radiusSquared = radius * radius;
            for (int x = centerX - radius; x <= centerX + radius; x++)
            {
                for (int y = centerY - radius; y <= centerY + radius; y++)
                {
                    if (x < 0 || y < 0 || x >= texture.width || y >= texture.height)
                    {
                        continue;
                    }

                    int dx = x - centerX;
                    int dy = y - centerY;
                    if (dx * dx + dy * dy <= radiusSquared)
                    {
                        texture.SetPixel(x, y, color);
                    }
                }
            }
        }

        private static void WriteToneWav(string assetPath, float frequency, float seconds, float volume)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(sampleRate * seconds);
            string fullPath = Path.GetFullPath(assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            using FileStream stream = File.Create(fullPath);
            using BinaryWriter writer = new BinaryWriter(stream);
            int byteRate = sampleRate * 2;
            int dataSize = sampleCount * 2;

            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + dataSize);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(sampleRate);
            writer.Write(byteRate);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(dataSize);

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = 1f - i / (float)sampleCount;
                short sample = (short)(Mathf.Sin(2f * Mathf.PI * frequency * t) * volume * envelope * short.MaxValue);
                writer.Write(sample);
            }
        }

        private static void WriteSvg(string fileName, string a, string b, string c, string d, string caption)
        {
            string svg =
$@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""1000"" height=""420"" viewBox=""0 0 1000 420"">
  <defs>
    <marker id=""arrow"" markerWidth=""10"" markerHeight=""10"" refX=""8"" refY=""3"" orient=""auto"" markerUnits=""strokeWidth"">
      <path d=""M0,0 L0,6 L9,3 z"" fill=""#1d3557"" />
    </marker>
  </defs>
  <rect width=""1000"" height=""420"" fill=""#f5f7fb""/>
  <text x=""500"" y=""54"" text-anchor=""middle"" font-family=""Arial"" font-size=""28"" fill=""#1d2530"">Deadline Descent Figure</text>
  <g font-family=""Arial"" font-size=""22"" fill=""#1d2530"" text-anchor=""middle"">
    <rect x=""70"" y=""140"" width=""180"" height=""92"" rx=""8"" fill=""#b8e0d2"" stroke=""#1d3557"" stroke-width=""3""/>
    <rect x=""300"" y=""140"" width=""180"" height=""92"" rx=""8"" fill=""#ffd166"" stroke=""#1d3557"" stroke-width=""3""/>
    <rect x=""530"" y=""140"" width=""180"" height=""92"" rx=""8"" fill=""#a9def9"" stroke=""#1d3557"" stroke-width=""3""/>
    <rect x=""760"" y=""140"" width=""180"" height=""92"" rx=""8"" fill=""#ffafcc"" stroke=""#1d3557"" stroke-width=""3""/>
    <text x=""160"" y=""195"">{a}</text>
    <text x=""390"" y=""195"">{b}</text>
    <text x=""620"" y=""195"">{c}</text>
    <text x=""850"" y=""195"">{d}</text>
  </g>
  <g stroke=""#1d3557"" stroke-width=""4"" marker-end=""url(#arrow)"">
    <line x1=""250"" y1=""186"" x2=""292"" y2=""186""/>
    <line x1=""480"" y1=""186"" x2=""522"" y2=""186""/>
    <line x1=""710"" y1=""186"" x2=""752"" y2=""186""/>
  </g>
  <text x=""500"" y=""315"" text-anchor=""middle"" font-family=""Arial"" font-size=""22"" fill=""#1d2530"">{caption}</text>
</svg>
";

            File.WriteAllText(FigureFolder + "/" + fileName, svg);
        }
    }
}
