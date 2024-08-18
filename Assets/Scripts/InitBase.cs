/*
 * Class: InitBase
 * Author: Yuchan Bae
 * Created: 오후 6:30:56
 * Description: (Write DESCRIPTION)
 */

using System;
using UnityEngine;

    public class InitBase : MonoBehaviour
    {
        private bool _initialized = false;

        private void Init()
        {
            _initialized = Initialize();
        }
        protected virtual bool Initialize()
        {
            return true;
        }
        protected virtual void Awake()
        {
            Init();
        }

        protected virtual void OnEnable()
        {
            if (!_initialized)
            {
                Init();
            }
        }

        protected virtual void OnDisable()
        {
            
        }

        protected virtual void Start()
        {
            if (!_initialized)
            {
                Init();
            }
        }
    }
