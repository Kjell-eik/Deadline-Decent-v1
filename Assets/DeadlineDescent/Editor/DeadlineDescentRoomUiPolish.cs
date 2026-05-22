using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeadlineDescent.EditorTools
{
    public static class DeadlineDescentRoomUiPolish
    {
        private const string GameScenePath = "Assets/DeadlineDescent/Scenes/GameScene.unity";

        [MenuItem("Deadline Descent/Polish Rooms 2-3 And HUD Text")]
        public static void PolishRoomsAndHudText()
        {
            DeadlineDescentHudPolish.PolishHudHearts();
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            RoomManager room1 = FindRoom("Room 1");
            RoomManager room2 = FindRoom("Room 2");
            RoomManager room3 = FindRoom("Room 3");

            if (room1 == null || room2 == null || room3 == null)
            {
                Debug.LogWarning("Could not find all three rooms for room polish.");
                return;
            }

            SetRoomObjectives(room1, room2, room3);
            MatchEnemyScaleToRoomOne(room1, room2);
            MatchEnemyScaleToRoomOne(room1, room3);
            AddRoomDecor(room1, room2, RoomDecorTheme.Lecture);
            AddRoomDecor(room1, room3, RoomDecorTheme.Study);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Deadline Descent room UI text, Room 2/3 decor, and enemy scale polish applied.");
        }

        private static RoomManager FindRoom(string namePart)
        {
            return UnityEngine.Object.FindObjectsByType<RoomManager>(FindObjectsInactive.Include)
                .FirstOrDefault(room => room.roomName.Contains(namePart, StringComparison.OrdinalIgnoreCase)
                    || room.name.Contains(namePart, StringComparison.OrdinalIgnoreCase));
        }

        private static void SetRoomObjectives(RoomManager room1, RoomManager room2, RoomManager room3)
        {
            room1.clearObjective = "Defeat the cafeteria professors.";
            room1.unlockedObjective = "Choose a green door: Lecture Hall or Study Room.";
            room1.roomClearMessage = "Cafeteria clear! Choose the lecture or study door.";

            room2.clearObjective = "Defeat the lecture professors.";
            room2.unlockedObjective = "Use the Final Exit to win, or return to Cafeteria.";
            room2.roomClearMessage = "Lecture hall clear! Final Exit and return door unlocked.";

            room3.clearObjective = "Defeat the study room professors.";
            room3.unlockedObjective = "Return to Cafeteria through the green door.";
            room3.roomClearMessage = "Study room clear! Return door unlocked.";

            EditorUtility.SetDirty(room1);
            EditorUtility.SetDirty(room2);
            EditorUtility.SetDirty(room3);
        }

        private static void MatchEnemyScaleToRoomOne(RoomManager room1, RoomManager targetRoom)
        {
            EnemyController referenceEnemy = room1.enemies?.FirstOrDefault(enemy => enemy != null);
            if (referenceEnemy == null)
            {
                return;
            }

            Vector3 referenceScale = referenceEnemy.transform.localScale;
            foreach (EnemyController enemy in targetRoom.GetComponentsInChildren<EnemyController>(true))
            {
                enemy.transform.localScale = referenceScale;
                EditorUtility.SetDirty(enemy.transform);
            }
        }

        private static void AddRoomDecor(RoomManager sourceRoom, RoomManager targetRoom, RoomDecorTheme theme)
        {
            Transform oldRoot = targetRoom.transform.Find("Room_Polish_Decor");
            if (oldRoot != null)
            {
                UnityEngine.Object.DestroyImmediate(oldRoot.gameObject);
            }

            GameObject decorRoot = new GameObject("Room_Polish_Decor");
            decorRoot.transform.SetParent(targetRoom.transform, false);

            if (theme == RoomDecorTheme.Lecture)
            {
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Rug_Decor", new[] { "CARPET", "RUG" }, targetRoom.playerBoundsCenter + new Vector2(0f, -2.55f), new Vector3(1.08f, 0.78f, 1f));
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Left_Shelf_Decor", new[] { "SHELF" }, targetRoom.playerBoundsCenter + new Vector2(-5.35f, 2.5f), new Vector3(0.9f, 0.9f, 1f));
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Right_Shelf_Decor", new[] { "SHELF" }, targetRoom.playerBoundsCenter + new Vector2(5.3f, -2.25f), new Vector3(0.82f, 0.82f, 1f));
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Plant_Decor", new[] { "PLANT", "FLOWER" }, targetRoom.playerBoundsCenter + new Vector2(-6.0f, -2.45f), new Vector3(0.95f, 0.95f, 1f));
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Chair_A_Decor", new[] { "CHAIR" }, targetRoom.playerBoundsCenter + new Vector2(-1.9f, 0.05f), Vector3.one);
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Chair_B_Decor", new[] { "CHAIR" }, targetRoom.playerBoundsCenter + new Vector2(0f, 0.05f), Vector3.one);
                AddDecorClone(sourceRoom, decorRoot.transform, "Lecture_Chair_C_Decor", new[] { "CHAIR" }, targetRoom.playerBoundsCenter + new Vector2(1.9f, 0.05f), Vector3.one);
                return;
            }

            AddDecorClone(sourceRoom, decorRoot.transform, "Study_Rug_Decor", new[] { "CARPET", "RUG" }, targetRoom.playerBoundsCenter + new Vector2(0f, -1.95f), new Vector3(0.95f, 0.78f, 1f));
            AddDecorClone(sourceRoom, decorRoot.transform, "Study_Left_Plant_Decor", new[] { "PLANT", "FLOWER" }, targetRoom.playerBoundsCenter + new Vector2(-5.8f, 2.35f), Vector3.one);
            AddDecorClone(sourceRoom, decorRoot.transform, "Study_Right_Shelf_Decor", new[] { "SHELF" }, targetRoom.playerBoundsCenter + new Vector2(5.25f, 2.1f), new Vector3(0.85f, 0.85f, 1f));
            AddDecorClone(sourceRoom, decorRoot.transform, "Study_Chair_Decor", new[] { "CHAIR" }, targetRoom.playerBoundsCenter + new Vector2(-1.1f, -0.3f), Vector3.one);
            AddDecorClone(sourceRoom, decorRoot.transform, "Study_Table_Decor", new[] { "TABLE", "DESK", "COUNTER" }, targetRoom.playerBoundsCenter + new Vector2(2.2f, -2.2f), new Vector3(0.72f, 0.72f, 1f));
        }

        private static void AddDecorClone(RoomManager sourceRoom, Transform parent, string name, string[] templateNameParts, Vector2 worldPosition, Vector3 scaleMultiplier)
        {
            Transform template = FindTemplate(sourceRoom, templateNameParts);
            if (template == null)
            {
                return;
            }

            GameObject clone = UnityEngine.Object.Instantiate(template.gameObject);
            clone.name = name;
            clone.transform.SetParent(parent, true);
            clone.transform.position = new Vector3(worldPosition.x, worldPosition.y, template.position.z);
            clone.transform.rotation = template.rotation;
            clone.transform.localScale = Vector3.Scale(template.localScale, scaleMultiplier);
            clone.SetActive(true);

            StripGameplayComponents(clone);

            foreach (Collider2D collider in clone.GetComponentsInChildren<Collider2D>(true))
            {
                UnityEngine.Object.DestroyImmediate(collider);
            }
        }

        private static Transform FindTemplate(RoomManager sourceRoom, string[] nameParts)
        {
            IEnumerable<Transform> candidates = sourceRoom.GetComponentsInChildren<SpriteRenderer>(true)
                .Select(renderer => renderer.transform)
                .Where(transform => IsSafeDecorTemplate(transform));

            Transform named = candidates.FirstOrDefault(transform =>
                nameParts.Any(part => transform.name.Contains(part, StringComparison.OrdinalIgnoreCase)));

            return named ?? candidates.FirstOrDefault();
        }

        private static bool IsSafeDecorTemplate(Transform transform)
        {
            string objectName = transform.name;
            if (objectName.StartsWith("Wall_", StringComparison.OrdinalIgnoreCase)
                || objectName.StartsWith("Floor", StringComparison.OrdinalIgnoreCase)
                || objectName.StartsWith("Room_Label", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return transform.GetComponentInParent<DoorController>() == null
                && transform.GetComponentInParent<EnemyController>() == null
                && transform.GetComponentInParent<PlayerController>() == null;
        }

        private static void StripGameplayComponents(GameObject clone)
        {
            foreach (Rigidbody2D body in clone.GetComponentsInChildren<Rigidbody2D>(true))
            {
                UnityEngine.Object.DestroyImmediate(body);
            }

            foreach (MonoBehaviour behaviour in clone.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour is DoorController || behaviour is EnemyController || behaviour is PlayerController || behaviour is SimplePixelBobAnimator || behaviour is DirectionalSpriteAnimator)
                {
                    UnityEngine.Object.DestroyImmediate(behaviour);
                }
            }
        }

        private enum RoomDecorTheme
        {
            Lecture,
            Study
        }
    }
}
