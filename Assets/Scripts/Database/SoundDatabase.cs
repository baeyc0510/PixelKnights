/*
 * Class: SoundDatabase
 * Author: Yuchan Bae
 * Created: 2024년 8월 16일 금요일
 * Description: (Write DESCRIPTION)
 */

using Sound;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Database
{
    public class SoundDatabase : DatabaseScriptableObject
    {
        [SerializeField] private List<SFXInfo> _sounds;
        public List<SFXInfo> Sounds =>  _sounds;
        
        public SFXInfo GetSoundDataByName(ESoundName soundName)
        {
            return _sounds.Find(sound => sound.SoundName == soundName);
        }

        public void InitDatabase()
        {
            if (_sounds == null)
            {
                _sounds = new List<SFXInfo>();
            }
            foreach (ESoundName soundName in Enum.GetValues(typeof(ESoundName)))
            {
                if (!Sounds.Any(sfx => sfx.SoundName == soundName))
                {
                    _sounds.Add(new SFXInfo(soundName));
                }
            }
        }
    }
}