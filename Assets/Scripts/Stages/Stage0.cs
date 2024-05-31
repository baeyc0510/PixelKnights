/*
 * Class: Stage0
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using Props;
using System.Collections;
using UnityEngine;

namespace Stages
{
    public class Stage0 : StageBase
    {
        [SerializeField] private TriggerArea _triggerArea;

        private void Awake()
        {
            StageId = 0;


        }

        private IEnumerator Start()
        {
            
            yield return null;

            //임시 버그 수정시 지우셔도 상관없습니다
            Managers.Gameplay.ChangeStage(this);
            //
        }

    }
}