/*
 * Class: Stage0
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using Props;
using UnityEngine;

namespace Stages
{
    public class Stage0 : StageBase
    {
        [SerializeField] private TriggerArea _triggerArea;

        private void Awake()
        {

            _triggerArea.OnTriggerEnter += HandleTriggerEnter;

        }

        private void HandleTriggerEnter(Collider2D d)
        {

            StageSystem.Instance.CurrentStage = 0;

        }
    }
}