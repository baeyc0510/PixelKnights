/*
 * Class: NPC_Smith
 * Author: Yuchan Bae
 * Created: 2024년 9월 22일 일요일
 * Description: (Write DESCRIPTION)
 */

using UI;
using UnityEngine;

namespace Character.NPC
{
    public class NPC_Smith : NPCBase
    {
        [SerializeField] private int _smithRescueId = 106;
        [SerializeField] private GameObject _rescuedSmith;
        [SerializeField] private GameObject _noSmith;
        [SerializeField] private GameObject _storeUIPrefab;
        private UI_Store _storeUI;
        private bool _rescued = false;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (Managers.QuestManager.IsCompletedOrFinished(106))
            {
                _rescued = true;
            }
            _rescuedSmith.SetActive(_rescued);
            _noSmith.SetActive(!_rescued);
        }

        protected override void Start()
        {
            base.Start();
            Managers.UIManager.AddUI(_storeUIPrefab);
            _storeUI = Managers.UIManager.GetUI<UI_Store>();
        }

        public override void Interact(SceneObject target)
        {
            InteractionTarget = target;
            Managers.UIManager.ShowUI(_storeUIPrefab);
            EndInteraction();
        }
    }
}