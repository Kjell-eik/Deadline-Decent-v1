using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeadlineDescent.EditorTools
{
    public static class DeadlineDescentRoomBranchUpdate
    {
        private const string Root = "Assets/DeadlineDescent";
        private const string GameScenePath = Root + "/Scenes/GameScene.unity";
        private const string DoorPrefabPath = Root + "/Prefabs/Door.prefab";
        private const string EnemyPrefabPath = Root + "/Prefabs/ProfessorEnemy.prefab";
        private const float ReadableAnimationFps = 5f;

        [MenuItem("Deadline Descent/Apply Room Branch Update")]
        public static void ApplyRoomBranchUpdate()
        {
            Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            RoomManager room1 = FindRoom("Room 1");
            RoomManager room2 = FindRoom("Room 2");
            if (room1 == null || room2 == null)
            {
                throw new InvalidOperationException("Room 1 and Room 2 must exist before applying the branch update.");
            }

            Vector2 room1Center = room1.playerBoundsCenter;
            Vector2 room2Center = room2.playerBoundsCenter;
            Vector2 room3Center = room1Center + new Vector2(0f, -12f);

            RoomManager room3 = FindRoom("Room 3") ?? CreateRoom("Room 3 - Student Apartment");

            ConfigureRoomText(room1,
                "Room 1 - Cafeteria",
                room1.clearObjective,
                "Room clear - choose the lecture or study door",
                "Cafeteria clear! Choose the lecture or study door.");

            ConfigureRoom(room2,
                "Room 2 - Lecture Hall",
                "Defeat every professor in the lecture hall",
                "Room clear - final exit or return to the cafeteria",
                "Lecture hall clear! The final exit and return door are unlocked.",
                true,
                room2Center,
                new Vector2(room2Center.x - 5.9f, room2Center.y));

            ConfigureRoom(room3,
                "Room 3 - Student Apartment",
                "Defeat every professor in the study room",
                "Room clear - return to the cafeteria",
                "Study room clear! The return door is unlocked.",
                false,
                room3Center,
                new Vector2(room3Center.x, room3Center.y + 2.45f));

            RebuildTargetRoomFromRoomOneStyle(room1, room2, room1Center, room2Center, "LECTURE HALL", RoomTheme.Lecture);
            RebuildTargetRoomFromRoomOneStyle(room1, room3, room1Center, room3Center, "STUDY ROOM", RoomTheme.Study);

            DoorController lectureDoor = FindDoor("Door_To_Lecture");
            if (lectureDoor == null)
            {
                lectureDoor = EnsureDoor(
                "Door_To_Lecture",
                room1.transform,
                null,
                room1Center + new Vector2(6.65f, 0f));
            }

            ConfigureDoor(lectureDoor, room1, room2, false, new Vector2(room2Center.x - 5.9f, room2Center.y));

            DoorController studyDoor = EnsureDoor(
                "Door_To_StudyRoom",
                room1.transform,
                lectureDoor,
                room1Center + new Vector2(0f, -3.25f));
            ConfigureDoor(studyDoor, room1, room3, false, new Vector2(room3Center.x, room3Center.y + 2.45f));

            DoorController lectureBackDoor = EnsureDoor(
                "Door_Lecture_Back_To_Cafeteria",
                room2.transform,
                lectureDoor,
                room2Center + new Vector2(-6.55f, 2.55f));
            ConfigureDoor(lectureBackDoor, room2, room1, false, room1Center + new Vector2(5.35f, 0f));

            DoorController finalExit = FindDoor("Final_Exit");
            if (finalExit == null)
            {
                finalExit = EnsureDoor(
                    "Final_Exit",
                    room2.transform,
                    lectureDoor,
                    room2Center + new Vector2(6.65f, 0f));
            }

            ConfigureDoor(finalExit, room2, null, true, Vector2.zero);

            DoorController studyBackDoor = EnsureDoor(
                "Door_StudyRoom_Back_To_Cafeteria",
                room3.transform,
                lectureDoor,
                room3Center + new Vector2(0f, 3.25f));
            ConfigureDoor(studyBackDoor, room3, room1, false, room1Center + new Vector2(0f, -2.45f));

            room1.doors = new[] { lectureDoor, studyDoor };
            room2.doors = new[] { lectureBackDoor, finalExit };
            room3.doors = new[] { studyBackDoor };

            room2.enemies = ConfigureExistingRoomEnemies(room2);
            room3.enemies = EnsureRoomEnemies(
                room3,
                new[]
                {
                    room3Center + new Vector2(-2.4f, -0.9f),
                    room3Center + new Vector2(2.35f, 1.05f)
                },
                2.35f);

            room1.gameObject.SetActive(true);
            room2.gameObject.SetActive(false);
            room3.gameObject.SetActive(false);

            SlowAnimationClips();

            EditorUtility.SetDirty(room1);
            EditorUtility.SetDirty(room2);
            EditorUtility.SetDirty(room3);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Deadline Descent small room branch update applied.");
        }

        private static RoomManager FindRoom(string namePart)
        {
            return UnityEngine.Object.FindObjectsByType<RoomManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(room => room.roomName.Contains(namePart, StringComparison.OrdinalIgnoreCase)
                    || room.name.Contains(namePart, StringComparison.OrdinalIgnoreCase));
        }

        private static RoomManager CreateRoom(string roomName)
        {
            GameObject roomObject = new GameObject(roomName);
            RoomManager room = roomObject.AddComponent<RoomManager>();
            room.roomName = roomName;
            return room;
        }

        private static void ConfigureRoomText(RoomManager room, string roomName, string clearObjective, string unlockedObjective, string clearMessage)
        {
            room.gameObject.name = roomName;
            room.roomName = roomName;
            room.clearObjective = clearObjective;
            room.unlockedObjective = unlockedObjective;
            room.roomClearMessage = clearMessage;
            EditorUtility.SetDirty(room);
        }

        private static void ConfigureRoom(
            RoomManager room,
            string roomName,
            string clearObjective,
            string unlockedObjective,
            string clearMessage,
            bool isFinalRoom,
            Vector2 center,
            Vector2 spawn)
        {
            ConfigureRoomText(room, roomName, clearObjective, unlockedObjective, clearMessage);
            room.isFinalRoom = isFinalRoom;
            room.playerSpawnPosition = spawn;
            room.playerBoundsCenter = center;
            room.playerBoundsSize = new Vector2(14f, 7.2f);
            room.cameraBoundsCenter = center;
            room.cameraBoundsSize = new Vector2(16f, 9f);
            EditorUtility.SetDirty(room);
        }

        private static void RebuildTargetRoomFromRoomOneStyle(
            RoomManager styleRoom,
            RoomManager targetRoom,
            Vector2 styleCenter,
            Vector2 targetCenter,
            string roomLabel,
            RoomTheme theme)
        {
            RemoveStaticChildren(targetRoom);

            Vector2 offset = targetCenter - styleCenter;
            Transform styleFloor = FindDirectChild(styleRoom, "Floor");
            if (styleFloor != null)
            {
                GameObject floor = CloneRoomStyleObject(styleFloor, targetRoom.transform, offset, "Floor");
                RemoveColliders(floor);
                TintFloorForTheme(floor, theme);
            }
            else
            {
                CreateFallbackFloor(targetRoom.transform, targetCenter);
            }

            List<Transform> styleWalls = GetDirectChildren(styleRoom)
                .Where(child => child.name.StartsWith("Wall_", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (styleWalls.Count > 0)
            {
                foreach (Transform wall in styleWalls)
                {
                    GameObject clone = CloneRoomStyleObject(wall, targetRoom.transform, offset, wall.name);
                    EnsureSolidBoxCollider(clone);
                }
            }
            else
            {
                CreateFallbackWalls(targetRoom.transform, targetCenter);
            }

            CreateRoomLabel(styleRoom, targetRoom.transform, targetCenter, roomLabel);
            CreateThemeProps(styleRoom, targetRoom.transform, targetCenter, theme);
        }

        private static void RemoveStaticChildren(RoomManager targetRoom)
        {
            List<GameObject> toRemove = new List<GameObject>();
            foreach (Transform child in targetRoom.transform)
            {
                if (IsRuntimeRoomObject(child))
                {
                    continue;
                }

                if (child.GetComponent<SpriteRenderer>() != null
                    || child.GetComponent<TextMesh>() != null
                    || child.name.StartsWith("Wall_", StringComparison.OrdinalIgnoreCase)
                    || child.name.StartsWith("Floor", StringComparison.OrdinalIgnoreCase)
                    || child.name.StartsWith("Room_Label", StringComparison.OrdinalIgnoreCase)
                    || child.name.Contains("Cover", StringComparison.OrdinalIgnoreCase)
                    || child.name.Contains("Desk", StringComparison.OrdinalIgnoreCase)
                    || child.name.Contains("Table", StringComparison.OrdinalIgnoreCase)
                    || child.name.Contains("Shelf", StringComparison.OrdinalIgnoreCase))
                {
                    toRemove.Add(child.gameObject);
                }
            }

            foreach (GameObject gameObject in toRemove)
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        private static bool IsRuntimeRoomObject(Transform child)
        {
            return child.GetComponentInChildren<DoorController>(true) != null
                || child.GetComponentInChildren<EnemyController>(true) != null
                || child.GetComponentInChildren<PlayerController>(true) != null;
        }

        private static GameObject CloneRoomStyleObject(Transform source, Transform targetParent, Vector2 offset, string objectName)
        {
            GameObject clone = UnityEngine.Object.Instantiate(source.gameObject);
            clone.name = objectName;
            clone.transform.SetParent(targetParent, true);
            clone.transform.position = source.position + new Vector3(offset.x, offset.y, 0f);
            clone.transform.rotation = source.rotation;
            clone.transform.localScale = source.localScale;
            clone.SetActive(true);
            return clone;
        }

        private static void CreateRoomLabel(RoomManager styleRoom, Transform targetParent, Vector2 center, string roomLabel)
        {
            Transform labelTemplate = GetDirectChildren(styleRoom)
                .FirstOrDefault(child => child.GetComponent<TextMesh>() != null && child.name.StartsWith("Room_Label", StringComparison.OrdinalIgnoreCase));

            GameObject labelObject;
            if (labelTemplate != null)
            {
                labelObject = CloneRoomStyleObject(labelTemplate, targetParent, center - styleRoom.playerBoundsCenter, "Room_Label_" + roomLabel.Replace(" ", "_"));
            }
            else
            {
                labelObject = new GameObject("Room_Label_" + roomLabel.Replace(" ", "_"));
                labelObject.transform.SetParent(targetParent, true);
                labelObject.transform.position = new Vector3(center.x, center.y + 3.55f, 0f);
                TextMesh createdText = labelObject.AddComponent<TextMesh>();
                createdText.fontSize = 36;
                createdText.characterSize = 0.08f;
                createdText.anchor = TextAnchor.MiddleCenter;
                createdText.alignment = TextAlignment.Center;
                createdText.color = new Color(0.88f, 0.92f, 1f, 1f);
            }

            TextMesh text = labelObject.GetComponent<TextMesh>();
            if (text != null)
            {
                text.text = roomLabel;
            }

            MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = -2;
            }
        }

        private static void CreateThemeProps(RoomManager styleRoom, Transform targetParent, Vector2 center, RoomTheme theme)
        {
            Transform propTemplate = FindPropTemplate(styleRoom);
            if (theme == RoomTheme.Lecture)
            {
                CreateCoverProp(propTemplate, targetParent, "Lecture_Desk_Cover_A", center + new Vector2(-2.7f, 1.05f), new Vector3(1.05f, 0.9f, 1f));
                CreateCoverProp(propTemplate, targetParent, "Lecture_Desk_Cover_B", center + new Vector2(2.55f, -1.25f), new Vector3(1.05f, 0.9f, 1f));
                return;
            }

            CreateCoverProp(propTemplate, targetParent, "Study_Desk_Cover", center + new Vector2(-2.15f, -1.2f), new Vector3(1.0f, 0.9f, 1f));
            CreateCoverProp(propTemplate, targetParent, "Bookshelf_Cover", center + new Vector2(2.5f, 1.15f), new Vector3(0.85f, 1.05f, 1f));
        }

        private static Transform FindPropTemplate(RoomManager styleRoom)
        {
            string[] propWords = { "Table", "Desk", "Cover", "Shelf", "Box", "Counter" };
            return GetDirectChildren(styleRoom)
                .FirstOrDefault(child =>
                    child.GetComponent<SpriteRenderer>() != null
                    && !child.name.StartsWith("Wall_", StringComparison.OrdinalIgnoreCase)
                    && !child.name.StartsWith("Floor", StringComparison.OrdinalIgnoreCase)
                    && !child.name.StartsWith("Room_Label", StringComparison.OrdinalIgnoreCase)
                    && propWords.Any(word => child.name.Contains(word, StringComparison.OrdinalIgnoreCase)));
        }

        private static void CreateCoverProp(Transform propTemplate, Transform targetParent, string name, Vector2 position, Vector3 scaleMultiplier)
        {
            GameObject prop;
            if (propTemplate != null)
            {
                prop = UnityEngine.Object.Instantiate(propTemplate.gameObject);
                prop.name = name;
                prop.transform.SetParent(targetParent, true);
                prop.transform.position = new Vector3(position.x, position.y, propTemplate.position.z);
                prop.transform.rotation = propTemplate.rotation;
                prop.transform.localScale = Vector3.Scale(propTemplate.localScale, scaleMultiplier);
            }
            else
            {
                prop = new GameObject(name);
                prop.transform.SetParent(targetParent, true);
                prop.transform.position = new Vector3(position.x, position.y, 0f);
                SpriteRenderer renderer = prop.AddComponent<SpriteRenderer>();
                renderer.sprite = LoadSpriteFallback("Table_Desk");
                renderer.sortingOrder = 2;
                renderer.drawMode = SpriteDrawMode.Sliced;
                renderer.size = new Vector2(1.6f, 0.8f);
            }

            prop.SetActive(true);
            EnsureSolidBoxCollider(prop);
        }

        private static DoorController FindDoor(string name)
        {
            return UnityEngine.Object.FindObjectsByType<DoorController>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(door => door.name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private static DoorController EnsureDoor(string name, Transform parent, DoorController styleDoor, Vector2 position)
        {
            DoorController existing = FindDoor(name);
            if (existing != null)
            {
                return existing;
            }

            GameObject doorObject;
            if (styleDoor != null)
            {
                doorObject = UnityEngine.Object.Instantiate(styleDoor.gameObject);
            }
            else
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DoorPrefabPath);
                doorObject = prefab != null
                    ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                    : new GameObject(name);
            }

            doorObject.name = name;
            doorObject.transform.SetParent(parent, true);
            doorObject.transform.position = new Vector3(position.x, position.y, 0f);
            doorObject.SetActive(true);

            DoorController door = doorObject.GetComponent<DoorController>();
            if (door == null)
            {
                door = doorObject.AddComponent<DoorController>();
            }

            EnsureDoorRendererAndCollider(door);
            return door;
        }

        private static void ConfigureDoor(DoorController door, RoomManager source, RoomManager target, bool finalExit, Vector2 targetSpawn)
        {
            if (door == null)
            {
                return;
            }

            door.transform.SetParent(source.transform, true);
            door.sourceRoom = source;
            door.targetRoom = target;
            door.finalExit = finalExit;
            door.startsLocked = true;
            door.targetSpawnPosition = targetSpawn;
            EnsureDoorRendererAndCollider(door);
            door.SetLocked(true);
            EditorUtility.SetDirty(door);
            EditorUtility.SetDirty(door.gameObject);
        }

        private static void EnsureDoorRendererAndCollider(DoorController door)
        {
            SpriteRenderer renderer = door.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = door.gameObject.AddComponent<SpriteRenderer>();
                renderer.sprite = LoadSpriteFallback("Door");
                renderer.sortingOrder = 3;
            }

            BoxCollider2D collider = door.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = door.gameObject.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(0.55f, 0.65f);
            }

            collider.isTrigger = true;
        }

        private static EnemyController[] ConfigureExistingRoomEnemies(RoomManager room)
        {
            EnemyController[] enemies = room.GetComponentsInChildren<EnemyController>(true);
            foreach (EnemyController enemy in enemies)
            {
                enemy.roomManager = room;
                EditorUtility.SetDirty(enemy);
            }

            return enemies;
        }

        private static EnemyController[] EnsureRoomEnemies(RoomManager room, Vector2[] positions, float speed)
        {
            List<EnemyController> enemies = room.GetComponentsInChildren<EnemyController>(true).ToList();
            for (int i = enemies.Count; i < positions.Length; i++)
            {
                EnemyController enemy = CreateEnemy(room.transform, "Professor_StudyRoom_" + (char)('A' + i), positions[i], speed);
                enemies.Add(enemy);
            }

            for (int i = 0; i < enemies.Count; i++)
            {
                EnemyController enemy = enemies[i];
                enemy.roomManager = room;
                enemy.speed = speed;
                enemy.maxHealth = 2;
                enemy.transform.position = positions[Mathf.Min(i, positions.Length - 1)];
                enemy.gameObject.SetActive(true);
                EditorUtility.SetDirty(enemy);
            }

            return enemies.ToArray();
        }

        private static EnemyController CreateEnemy(Transform parent, string name, Vector2 position, float speed)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabPath);
            GameObject enemyObject;
            if (prefab != null)
            {
                enemyObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                enemyObject = new GameObject(name);
                enemyObject.AddComponent<Rigidbody2D>().gravityScale = 0f;
                enemyObject.AddComponent<CircleCollider2D>().radius = 0.4f;
                enemyObject.AddComponent<EnemyController>();
            }

            enemyObject.name = name;
            enemyObject.transform.SetParent(parent, true);
            enemyObject.transform.position = new Vector3(position.x, position.y, 0f);
            EnemyController enemy = enemyObject.GetComponent<EnemyController>();
            enemy.speed = speed;
            enemy.maxHealth = 2;
            return enemy;
        }

        private static void SlowAnimationClips()
        {
            string[] clipPaths = AssetDatabase.FindAssets("t:AnimationClip", new[] { Root + "/Animations" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path =>
                    path.Contains("/Player/Player_Walk_", StringComparison.OrdinalIgnoreCase)
                    || path.Contains("/Enemy/Enemy_Walk_", StringComparison.OrdinalIgnoreCase)
                    || path.Contains("/Enemy/Enemy_Idle_", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string path in clipPaths)
            {
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clip == null)
                {
                    continue;
                }

                clip.frameRate = ReadableAnimationFps;

                foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
                {
                    if (binding.type != typeof(SpriteRenderer) || binding.propertyName != "m_Sprite")
                    {
                        continue;
                    }

                    ObjectReferenceKeyframe[] frames = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                    for (int i = 0; i < frames.Length; i++)
                    {
                        frames[i].time = i / ReadableAnimationFps;
                    }

                    AnimationUtility.SetObjectReferenceCurve(clip, binding, frames);
                }

                AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = clip.name.Contains("_Walk_", StringComparison.OrdinalIgnoreCase)
                    || clip.name.Contains("_Idle_", StringComparison.OrdinalIgnoreCase);
                AnimationUtility.SetAnimationClipSettings(clip, settings);
                EditorUtility.SetDirty(clip);
            }

            SetDirectionalPlaybackSpeedToClipTiming();
        }

        private static void SetDirectionalPlaybackSpeedToClipTiming()
        {
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/StudentPlayer.prefab");
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/Prefabs/ProfessorEnemy.prefab");
            SetPrefabDirectionalSpeed(playerPrefab);
            SetPrefabDirectionalSpeed(enemyPrefab);

            foreach (DirectionalSpriteAnimator animator in UnityEngine.Object.FindObjectsByType<DirectionalSpriteAnimator>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                animator.animationPlaybackSpeed = 1f;
                EditorUtility.SetDirty(animator);
            }
        }

        private static void SetPrefabDirectionalSpeed(GameObject prefab)
        {
            if (prefab == null)
            {
                return;
            }

            string path = AssetDatabase.GetAssetPath(prefab);
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                DirectionalSpriteAnimator animator = root.GetComponent<DirectionalSpriteAnimator>();
                if (animator != null)
                {
                    animator.animationPlaybackSpeed = 1f;
                    EditorUtility.SetDirty(animator);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void EnsureSolidBoxCollider(GameObject gameObject)
        {
            BoxCollider2D collider = gameObject.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = gameObject.AddComponent<BoxCollider2D>();
                SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    collider.size = renderer.drawMode == SpriteDrawMode.Simple && renderer.sprite != null
                        ? (Vector2)renderer.sprite.bounds.size
                        : renderer.size;
                }
            }

            collider.isTrigger = false;
            EditorUtility.SetDirty(collider);
        }

        private static void RemoveColliders(GameObject gameObject)
        {
            foreach (Collider2D collider in gameObject.GetComponents<Collider2D>())
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }
        }

        private static void TintFloorForTheme(GameObject floor, RoomTheme theme)
        {
            SpriteRenderer renderer = floor.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                return;
            }

            renderer.color = theme == RoomTheme.Lecture
                ? new Color(0.88f, 0.93f, 1f, renderer.color.a)
                : new Color(0.94f, 0.90f, 0.84f, renderer.color.a);
        }

        private static void CreateFallbackFloor(Transform parent, Vector2 center)
        {
            GameObject floor = new GameObject("Floor");
            floor.transform.SetParent(parent, true);
            floor.transform.position = new Vector3(center.x, center.y, 0f);
            SpriteRenderer renderer = floor.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSpriteFallback("Floor_Cafeteria");
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = new Vector2(16f, 9f);
            renderer.sortingOrder = -4;
        }

        private static void CreateFallbackWalls(Transform parent, Vector2 center)
        {
            CreateFallbackWall(parent, "Wall_North", center + new Vector2(0f, 4.8f), new Vector2(17f, 0.65f));
            CreateFallbackWall(parent, "Wall_South", center + new Vector2(0f, -4.8f), new Vector2(17f, 0.65f));
            CreateFallbackWall(parent, "Wall_West", center + new Vector2(-8.5f, 0f), new Vector2(0.65f, 9.6f));
            CreateFallbackWall(parent, "Wall_East", center + new Vector2(8.5f, 0f), new Vector2(0.65f, 9.6f));

            CreateFallbackWall(parent, "Wall_Corner_NW", center + new Vector2(-8.5f, 4.8f), new Vector2(0.75f, 0.75f));
            CreateFallbackWall(parent, "Wall_Corner_NE", center + new Vector2(8.5f, 4.8f), new Vector2(0.75f, 0.75f));
            CreateFallbackWall(parent, "Wall_Corner_SW", center + new Vector2(-8.5f, -4.8f), new Vector2(0.75f, 0.75f));
            CreateFallbackWall(parent, "Wall_Corner_SE", center + new Vector2(8.5f, -4.8f), new Vector2(0.75f, 0.75f));
        }

        private static void CreateFallbackWall(Transform parent, string name, Vector2 position, Vector2 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, true);
            wall.transform.position = new Vector3(position.x, position.y, 0f);
            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSpriteFallback("Wall_Block");
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.sortingOrder = 1;
            BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
            collider.size = size;
        }

        private static Sprite LoadSpriteFallback(string baseName)
        {
            string[] guids = AssetDatabase.FindAssets(baseName + " t:Sprite", new[] { Root + "/Sprites" });
            foreach (string guid in guids)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(guid));
                if (sprite != null)
                {
                    return sprite;
                }
            }

            return null;
        }

        private static Transform FindDirectChild(RoomManager room, string childName)
        {
            return GetDirectChildren(room)
                .FirstOrDefault(child => child.name.Equals(childName, StringComparison.OrdinalIgnoreCase));
        }

        private static IEnumerable<Transform> GetDirectChildren(RoomManager room)
        {
            foreach (Transform child in room.transform)
            {
                yield return child;
            }
        }

        private enum RoomTheme
        {
            Lecture,
            Study
        }
    }
}
