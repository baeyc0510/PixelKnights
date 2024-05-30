/*
* Class: Class
* Author: 최대원
* Created: 2024년 5월 31일 금요일
* Description: 사운드 플레이 가능을 표현하는 interface
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISoundPlayable
{

    public AudioClip PlayClip { get; set; }

}
