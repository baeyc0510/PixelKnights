/*
 * Class: Manager_Data
 * Author: Yuchan Bae
 * Created: 2024년 4월 25일 목요일
 * Description: 게임 데이터 관리 매니저 (ItemData, QuestData, CharacterData, RewardData)
 */


using Character;
using Character.Player;
using Database;
using DialogueSystem;
using Item;
using QuestSystem;
using Sound;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class Manager_Data : IDisposable
{
    // CharacterId, CharacterData
    private CharacterDatabase _characterDatabase;
    // ItemId,ItemData
    private ItemDatabase _itemDatabase;
    // QuestId,QuestData 
    private QuestDatabase _questDatabase;
    // QuestId,QuestData 
    private DialogueDatabase _dialogueDatabase;
    private SoundDatabase _soundDatabase;
    private ItemDropDatabase _itemDropDatabase;
    
    
    public ItemDropDatabase GetItemDropDatabase()
    {
        if (_itemDropDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<ItemDropDatabase>("ItemDropDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<ItemDropDatabase>("ItemDropDatabase");
            InitDatabase<ItemDropDatabase>(loaded);
        }
        return _itemDropDatabase;
    }
    
    public CharacterDatabase GetCharacterDatabase()
    {
        if (_characterDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<CharacterDatabase>("CharacterDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<CharacterDatabase>("CharacterDatabase");
            InitDatabase<CharacterDatabase>(loaded);
        }
        return _characterDatabase;
    }

    public ItemDatabase GetItemDatabase()
    {
        if (_itemDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<ItemDatabase>("ItemDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<ItemDatabase>("ItemDatabase");
            InitDatabase<ItemDatabase>(loaded);
        }

        return  _itemDatabase;
    }

    public QuestDatabase GetQuestDatabase()
    {
        if (_questDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<QuestDatabase>("QuestDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<QuestDatabase>("QuestDatabase");
            InitDatabase<QuestDatabase>(loaded);
        }
        return _questDatabase;
    }

    public DialogueDatabase GetDialogueDatabase()
    {
        if (_dialogueDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<DialogueDatabase>("DialogueDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<DialogueDatabase>("DialogueDatabase");
            InitDatabase<DialogueDatabase>(loaded);
        }
        return _dialogueDatabase;
    }

    public SoundDatabase GetSoundDatabase()
    {
        if (_soundDatabase == null)
        {
            Managers.AssetManager.LoadSynchronous<SoundDatabase>("SoundDatabase");
            var loaded = Managers.AssetManager.GetLoadedAsset<SoundDatabase>("SoundDatabase");
            InitDatabase<SoundDatabase>(loaded);
        }
        return _soundDatabase;
    }
    

    private Dictionary<int, CharacterData> _characters = new Dictionary<int, CharacterData>();
    private Dictionary<int, ItemData> _items = new Dictionary<int, ItemData>();
    private Dictionary<int, QuestData> _quests= new Dictionary<int, QuestData>();
    private Dictionary<int, DialogueData> _dialogues= new Dictionary<int, DialogueData>();
    private Dictionary<ESoundName, SFXInfo> _sounds= new Dictionary<ESoundName, SFXInfo>();
    private Dictionary<int, ItemDropTableData> _dropTables= new Dictionary<int, ItemDropTableData>();
    
    
    public void LoadAllData(Action<string, int, int> progress)
    {
        int loadCount = 0;
        int totalCount = 6; 
        
        LoadDatabase<CharacterDatabase>(() => { ++loadCount; progress.Invoke("Load Character Data", loadCount, totalCount);},"Characters");
        LoadDatabase<ItemDatabase>(() => { ++loadCount; progress.Invoke("Load Item Data", loadCount, totalCount);},"Items");
        LoadDatabase<QuestDatabase>(() => { ++loadCount; progress.Invoke("Load Quest Data",loadCount,totalCount);},"Quests");
        LoadDatabase<DialogueDatabase>(() => { ++loadCount; progress.Invoke("Load Dialogue Data",loadCount,totalCount);},"Dialogues");
        LoadDatabase<SoundDatabase>(() => { ++loadCount; progress.Invoke("Load Sound Data",loadCount,totalCount);},"Sounds");
        LoadDatabase<ItemDropDatabase>(() => { ++loadCount; progress.Invoke("Load ItemDrop Data",loadCount,totalCount);},"ItemDrops");
    }

    private void LoadDatabase<T>(Action onCompleted, string label) where T : ScriptableObject
    {
        Managers.AssetManager.LoadAllAsync<T>(label, (key, count, totalCount) =>
        {
            T loaded = Managers.AssetManager.GetLoadedAsset<T>(key);
            InitDatabase(loaded);

            if (count == totalCount)
            {
                onCompleted.Invoke();
            }
        });
    }

    private void InitDatabase<T>(T loadedDatabaseAsset) where T : ScriptableObject
    {
        T database = Object.Instantiate(loadedDatabaseAsset);
            
        if (database != null)
        {
            if (typeof(T) == typeof(CharacterDatabase))
            {
                _characterDatabase = database as CharacterDatabase;
                    
                if (_characterDatabase != null)
                {
                    foreach (var data in _characterDatabase.Characters)
                    {
                        _characters.TryAdd(data.CharacterID, data);
                    }    
                }
            }
            else if (typeof(T) == typeof(ItemDatabase))
            {
                _itemDatabase = database as ItemDatabase;
                            
                if (_itemDatabase != null)
                {
                    foreach (var data in _itemDatabase.Items)
                    {
                        _items.TryAdd(data.ItemId, data);
                    }    
                }
            }
            else if (typeof(T) == typeof(QuestDatabase))
            {
                _questDatabase = database as QuestDatabase;
                            
                if (_questDatabase != null)
                {
                    foreach (var data in _questDatabase.Quests)
                    {
                        _quests.TryAdd(data.QuestId, data);
                    }    
                }
            }
            else if (typeof(T) == typeof(DialogueDatabase))
            {
                _dialogueDatabase = database as DialogueDatabase;
                
                if (_dialogueDatabase != null)
                {
                    foreach (var data in _dialogueDatabase.Dialogues)
                    {
                        _dialogues.TryAdd(data.DialogueId, data);
                    }
                }
            }
            else if (typeof(T) == typeof(SoundDatabase))
            {
                _soundDatabase = database as SoundDatabase;
                if (_soundDatabase != null)
                {
                    foreach (var data in _soundDatabase.Sounds)
                    {
                        _sounds.TryAdd(data.SoundName, data);
                    }
                }
            }
            else if (typeof(T) == typeof(ItemDropDatabase))
            {
                _itemDropDatabase = database as ItemDropDatabase;
                if (_itemDropDatabase != null)
                {
                    foreach (var data in _itemDropDatabase.ItemDropTables)
                    {
                        _dropTables.TryAdd(data.TableId, data);
                    }
                }
            }
        }
    }

    public ItemDropTableData GetItemDropTable(int tableId)
    {
        if (GetItemDropDatabase() == null)
        {
            Debug.Log("Cannot Load ItemDropDatabase");
        }

        return _dropTables.GetValueOrDefault(tableId, null);
    }
    public CharacterData GetCharacterData(int characterId)
    {
        if (GetCharacterDatabase() == null)
        {
            Debug.Log("Cannot Load CharacterDatabase");
        }

        if (characterId == 0)
        {
            PlayerBase player = Managers.Gameplay.GetPlayer();
            if(player != null)
            {
                characterId = player.CharacterId;    
            }
        }
        
        return _characters.GetValueOrDefault(characterId, null);
    }
    public ItemData GetItemData(int itemId)
    {
        if (GetItemDatabase() == null)
        {
            Debug.Log("Cannot Load ItemDatabase");
        }
        return _items.GetValueOrDefault(itemId,null);
    }
    public QuestData GetQuestData(int questId)
    {
        if (GetQuestDatabase() == null)
        {
            Debug.Log("Cannot Load QuestDatabase");
        }
        return _quests.GetValueOrDefault(questId,null);
    }

    public DialogueData GetDialogueData(int dialogueId)
    {
        if (GetDialogueDatabase() == null)
        {
            Debug.Log("Cannot Load DialogueDatabase");
        }
        return _dialogues.GetValueOrDefault(dialogueId,null);
    }

    public SFXInfo GetSoundData(ESoundName soundName)
    {
        if (GetSoundDatabase() == null)
        {
            Debug.Log("Cannot Load SoundDatabase");
        }

        return _sounds.GetValueOrDefault(soundName, null);
    }

    public void Dispose()
    {
        _characterDatabase = null;
        _itemDatabase = null;
        _questDatabase = null;

    }

}
