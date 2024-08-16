using Database;

namespace Utils.Editor.Database
{
    using Database;
    using System.IO;
    using UnityEditor;
    using UnityEngine;
    
    public class DatabaseLoader<T> : UnityEditor.Editor where T : ScriptableObject
    {
        private static string assetFolderPath = "Assets/@Resources/Data/Database"; // 기본 데이터베이스 폴더 경로
        private static string assetFileName = typeof(T).Name + ".asset"; // 기본 파일 이름
        private static string jsonFilePath = "Assets/@Resources/Data/Database/" + typeof(T).Name + ".json"; // 기본 JSON 파일 경로

        // 특정 데이터베이스 에셋을 가져오거나 없으면 생성하는 메서드
        public static T GetOrCreateDatabase()
        {
            // 폴더가 존재하지 않으면 생성
            if (!Directory.Exists(assetFolderPath))
            {
                Directory.CreateDirectory(assetFolderPath);
                AssetDatabase.Refresh(); // 에셋 데이터베이스 갱신
            }

            // 에셋 경로 생성
            string assetPath = Path.Combine(assetFolderPath, assetFileName);
            
            // 에셋이 존재하는지 확인
            T database = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (database == null)
            {
                // 에셋이 없으면 새로 생성
                database = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(database, assetPath);
                AssetDatabase.SaveAssets();
                Debug.Log($"새로운 {typeof(T).Name} 에셋이 생성되었습니다: {assetPath}");
            }
            else
            {
                Debug.Log($"{typeof(T).Name} 에셋이 로드되었습니다: {assetPath}");
            }

            return database;
        }

        // 메뉴에 데이터베이스를 JSON으로 저장하는 기능 추가
        public static void SaveToJson()
        {
            T database = GetOrCreateDatabase();
            if (database != null)
            {
                string json = JsonUtility.ToJson(database, true); // JSON 형식으로 변환 (Pretty Print)
                File.WriteAllText(jsonFilePath, json); // 파일로 저장
                Debug.Log($"{typeof(T).Name} 저장됨: {jsonFilePath}");
                AssetDatabase.Refresh(); // 에셋 데이터베이스 갱신
            }
        }

        // 메뉴에 데이터베이스를 JSON에서 로드하는 기능 추가
        public static void LoadFromJson()
        {
            T database = GetOrCreateDatabase();
            if (database != null)
            {
                if (File.Exists(jsonFilePath))
                {
                    string json = File.ReadAllText(jsonFilePath); // JSON 파일 읽기
                    JsonUtility.FromJsonOverwrite(json, database); // JSON 데이터를 기존 ScriptableObject에 덮어쓰기
                    Debug.Log($"{typeof(T).Name} 로드됨");
                    EditorUtility.SetDirty(database); // 변경사항을 에디터에 반영
                    AssetDatabase.SaveAssets(); // 에셋 저장
                }
                else
                {
                    Debug.LogError($"파일을 찾을 수 없습니다: {jsonFilePath}");
                }
            }
        }
    }

    public class DatabaseLoader : DatabaseLoader<CharacterDatabase>
    {
        [MenuItem("Tools/Database/Save CharacterDatabase to JSON")]
        public static void SaveCharacterDatabase() => SaveToJson();

        [MenuItem("Tools/Database/Load CharacterDatabase from JSON")]
        public static void LoadCharacterDatabase() => LoadFromJson();
    }

    public class ItemDatabaseLoader : DatabaseLoader<ItemDatabase>
    {
        [MenuItem("Tools/Database/Save ItemDatabase to JSON")]
        public static void SaveItemDatabase() => SaveToJson();

        [MenuItem("Tools/Database/Load ItemDatabase from JSON")]
        public static void LoadItemDatabase() => LoadFromJson();
    }

    public class QuestDatabaseLoader : DatabaseLoader<QuestDatabase>
    {
        [MenuItem("Tools/Database/Save QuestDatabase to JSON")]
        public static void SaveQuestDatabase() => SaveToJson();

        [MenuItem("Tools/Database/Load QuestDatabase from JSON")]
        public static void LoadQuestDatabase() => LoadFromJson();
    }

    public class DialogueDatabaseLoader : DatabaseLoader<DialogueDatabase>
    {
        [MenuItem("Tools/Database/Save DialogueDatabase to JSON")]
        public static void SaveDialogueDatabase() => SaveToJson();

        [MenuItem("Tools/Database/Load DialogueDatabase from JSON")]
        public static void LoadDialogueDatabase() => LoadFromJson();
    }
    
    public class SoundDatabaseLoader : DatabaseLoader<SoundDatabase>
    {
        [MenuItem("Tools/Database/Save SoundDatabase to JSON")]
        public static void SaveDialogueDatabase() => SaveToJson();

        [MenuItem("Tools/Database/Load SoundDatabase from JSON")]
        public static void LoadDialogueDatabase() => LoadFromJson();
    }
}
