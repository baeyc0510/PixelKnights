/*
 * Class: Stage1
 * Author: Yuchan Bae
 * Created: 2024년 4월 30일 화요일
 * Description: (Write DESCRIPTION)
 */

using Props;
using System;
using UnityEngine;

namespace Stages
{
    public class Stage1 : StageBase
    {

        [SerializeField] private TriggerArea _triggerArea;

        private void Awake()
        {

            _triggerArea.OnTriggerEnter += HandleTriggerEnter;

        }

        private void HandleTriggerEnter(Collider2D d)
        {

            if (d.transform.CompareTag("Player"))
            {

                StageSystem.Instance.CurrentStage = 1;

            }


        }
    }
}