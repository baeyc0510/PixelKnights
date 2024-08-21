/*
 * Class: Portal
 * Author: Yuchan Bae
 * Created: 오후 5:57:23
 * Description: (Write DESCRIPTION)
 */

using Character.Player;
using Controller;
using Sound;
using Stages;
using UnityEngine;
using Utils;

namespace Props
{
    public class Portal : PropBase
    {
        public StageBase OwnerStage { get; private set; }
        public Portal TargetPortal;

        protected override void Awake()
        {
            base.Awake();
            OwnerStage = GetComponentInParent<StageBase>();
        }
    }
}