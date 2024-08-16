/*
 * Class: CharacterDatabase
 * Author: Yuchan Bae
 * Created: 2024년 8월 13일 화요일
 * Description: (Write DESCRIPTION)
 */

using Character;
using System.Collections.Generic;
using UnityEngine;

namespace Database
{
    [CreateAssetMenu(fileName = "CharacterDatabase", menuName = "Database/CharacterDatabase")]
    public class CharacterDatabase : DatabaseScriptableObject
    {
        [SerializeField]
        private List<CharacterData> _characters;

        public List<CharacterData> Characters => _characters;
        
        // 캐릭터 ID로 데이터를 검색하는 메서드
        public CharacterData GetCharacterDataByID(int id)
        {
            return _characters.Find(character => character.CharacterID == id);
        }
    }
}