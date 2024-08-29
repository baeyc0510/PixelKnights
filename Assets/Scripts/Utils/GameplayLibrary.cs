/*
 * Class: GameplayLibrary
 * Author: Yuchan Bae
 * Created: 2024년 3월 30일 토요일
 * Description: Gameplay 관련 유틸 함수 라이브러리
 */

using AbilitySystem;
using Controller;
using CustomEvents;
using GameplayTagSystem;
using GameplayTagSystem.Event;
using Item;
using Projectile;
using Stages;
using UI;
using UnityEngine;
using VFX;
using Object = UnityEngine.Object;

namespace Utils
{
    public static class GameplayLibrary
    {
        /// <summary>
        /// 현재 GameState에 등록된 Player Controller 반환
        /// </summary>
        /// <returns>현재 Player Controller</returns>
        public static PlayerController GetPlayerController()
        {
            return Managers.Gameplay.GetPlayerController();
        }
    // ~ Begin Object Manager Interface
        public static void Destroy(GameObject go)
        {
            Managers.ObjectManager.DestroyObject(go);
        }
        /// <summary>
        /// T의 이름을 Primary 키 값으로하는 프리팹 에셋을 찾아 Spawn
        /// </summary>
        /// <param name="position">Spawn 위치</param>
        /// <typeparam name="T">컴포넌트</typeparam>
        /// <returns>Spawn된 오브젝트의 T타입 컴포넌트</returns>
        public static T SpawnFromTypeName<T>(Vector3 position) where T : Object
        {
            return Managers.ObjectManager.SpawnPrefabFromTypeName<T>(position);
        }
        /// <summary>
        /// 프리팹 이름을 Primary 키값으로 하는 프리팹 에셋을 찾아 Spawn
        /// </summary>
        /// <param name="prefabName">프리팹 에셋의 키 값</param>
        /// <param name="position">Spawn 위치</param>
        /// <returns></returns>
        public static GameObject SpawnPrefab(string prefabName, Vector3 position)
        {
            return Managers.ObjectManager.SpawnPrefab(prefabName, position);
        }

        // public static void GetObjectsByName(string nameToFind, List<GameObject> objects)
        // {
        //     Managers.ObjectManager.GetObjectsByName(nameToFind,objects);
        // }
        //
        // public static void GetObjectsByName<T>(string nameToFind,List<T> objects)
        // {
        //     Managers.ObjectManager.GetObjectsByName<T>(nameToFind,objects);
        // }

        /// <summary>
        /// 키값에 해당하는 에셋을 인스턴스화
        /// </summary>
        /// <param name="key">에셋 키</param>
        /// <param name="parent">부모 Transform</param>
        /// <param name="keepInMemory">ObjectManager 캐싱 여부</param>
        /// <returns>인스턴스화된 오브젝트</returns>
        public static GameObject InstantiatePrefab(string key, Transform parent = null, bool keepInMemory = false)
        {
            return Managers.ObjectManager.InstantiatePrefab(key, parent, keepInMemory);
        }
        // ~ End Object Manager Interface

        /// <summary>
        /// SceneItemObject를 지정된 위치에 Spawn
        /// </summary>
        /// <param name="stage">아이템이 소환되는 Stage</param>
        /// <param name="itemId">해당 아이템 Id</param>
        /// <param name="position">Spawn 위치</param>
        /// <returns>소환된 오브젝트의 SceneItemObject 컴포넌트</returns>
        public static SceneItemObject SpawnItem(StageBase stage, int itemId,Vector3 position, int amount = 1)
        {
            ItemData itemData = Managers.DataManager.GetItemData(itemId);
        
            if (itemData != null)
            {
                ItemInstance itemInstance = itemData.CreateItemInstance();
                itemInstance.StackCount = amount;
                return SpawnItem(stage,itemInstance,position);
            }

            return null;
        }

        /// <summary>
        /// SceneItemObject를 지정된 위치에 Spawn
        /// </summary>
        /// <param name="itemInstance">해당 아이템 인스턴스</param>
        /// <param name="position">Spawn 위치</param>
        /// <param name="stage">아이템이 소환되는 Stage</param>
        /// <returns>소환된 오브젝트의 SceneItemObject 컴포넌트</returns>
        public static SceneItemObject SpawnItem(StageBase stage,  ItemInstance itemInstance,Vector3 position)
        {
            if (itemInstance == null)
            {
                return null;
            }

            ItemData itemData = itemInstance.Data;
        
            if (itemData != null)
            {
                SceneItemObject itemObject = Managers.ObjectManager.Spawn<SceneItemObject>(position, stage?.transform, itemData.ItemName);
                itemObject.Init(itemInstance);
                return itemObject;
            }

            return null;
        }
    
        /// <summary>
        /// VFX 프리팹을 지정한 위치에 Spawn하고 해당 게임 오브젝트의 VFXComponent를 반환
        /// </summary>
        /// <param name="vfxPrefab">Spawn할 프리팹</param>
        /// <param name="position">Spawn 위치</param>
        /// <returns>VFX오브젝트의 VFXComponent</returns>
        public static VFXComponent SpawnVFX(GameObject vfxPrefab, Vector3 position)
        {
            GameObject root = GameObject.Find("VFX_Root"); 
            if (root is null || root.transform.root != root.transform)
            {
                root = new GameObject { name ="VFX_Root"};
            }
        
            if (vfxPrefab != null)
            {
                GameObject go = Object.Instantiate(vfxPrefab, root.transform, true);
                go.transform.position = position;
            
                VFXComponent vfxComponent = go.GetComponent<VFXComponent>();
            
                if (vfxComponent is null)
                {
                    Destroy(go);
                    return null;
                }

                return vfxComponent;
            }

            return null;
        }

        /// <summary>
        /// VFX 프리팹을 부모 Transform 위치에 소환하고 해당 게임 오브젝트의 VFXComponent를 반환. VFX오브젝트는 부모의 VFX_Root에 부착된다.
        /// </summary>
        /// <param name="vfxPrefab">소환할 프리팹</param>
        /// <param name="parent">VFX오브젝트의 부모 Transform</param>
        /// <param name="offset">소환 위치 offset</param>
        /// <returns>소환된 VFXComponent</returns>
        /// <returns>소환된 VFXComponent</returns>
        public static VFXComponent SpawnVFX(GameObject vfxPrefab, Transform parent, Vector3 offset = new Vector3())
        {
            if (vfxPrefab != null)
            {
                Transform root = parent.transform.Find("VFX_Root");
                if (root is null)
                {
                    GameObject rootObject = new GameObject { name ="VFX_Root"};
                    root = rootObject.transform;
                    root.SetParent(parent);
                }
            
                GameObject go = Object.Instantiate(vfxPrefab, root, true);
                go.transform.position = parent.position + offset;

                VFXComponent vfxComponent = go.GetComponent<VFXComponent>();
            
                if (vfxComponent is null)
                {
                    Destroy(go);
                    return null;
                }

                return vfxComponent;
            }

            return null;
        }
        
        /// <summary>
        /// 투사체 소환 및 발사
        /// </summary>
        /// <param name="projectilePrefab">투사체 프리팹</param>
        /// <param name="from">초기 위치</param>
        /// <param name="direction">발사 방향</param>
        /// <returns></returns>
        public static ProjectileComponent SpawnProjectile(GameObject projectilePrefab, Vector2 from, Vector2 direction)
        {
            if (projectilePrefab != null)
            {
                GameObject go = Object.Instantiate(projectilePrefab,from,Quaternion.identity);

                if (go.TryGetComponent<ProjectileComponent>(out var projectile))
                {
                    projectile.Launch(direction);
                    return projectile;
                }
            }

            return null;
        }

        /// <summary>
        /// Floating Text를 소환하고 UI_FloatingText 컴포넌트 반환
        /// </summary>
        /// <param name="floatingTextPrefab">텍스트 프리팹</param>
        /// <param name="target">소환할 타겟 위치</param>
        /// <param name="text">텍스트 내용</param>
        /// <returns>소환된 UI_FloatingText 컴포넌트</returns>
        public static UI_FloatingText SpawnFloatingText(GameObject floatingTextPrefab, Vector3 position, string text)
        {
            if (floatingTextPrefab == null)
            {
                return null;
            }
            
            GameObject go = Object.Instantiate(floatingTextPrefab, position, Quaternion.identity);
                
            if (go.TryGetComponent<UI_FloatingText>(out var floatingText))
            {
                floatingText.SetTextAndPlay(text);
                return floatingText;
            }

            return null;
        }

        // Interaction

        public static void EndInteraction(SceneObject target)
        {
            GameplayEventManager.SendGameplayEvent(target.gameObject,new GameplayEvent(GameplayTags.Event_EndInteraction));
        }
        
        // Meta
        public static LayerMask GroundLayer => LayerMask.GetMask("Ground");

        public static LayerMask CreatureLayer => LayerMask.GetMask("Creature");

        public static LayerMask ItemLayer => LayerMask.GetMask("Item");

        public static LayerMask InteractionLayer => LayerMask.GetMask("Interaction");
    }
}
