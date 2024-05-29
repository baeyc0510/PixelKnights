/*
* Class: TalkDataSO
* Author: 최대원
* Created: 2024년 4월 19일 금요일
* Description: 대화 데이터 SO
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 대화 하나의 데이터
/// </summary>
[System.Serializable]
public struct TalkData
{

    /// <summary>
    /// 이름
    /// </summary>
    public string TalkName;

    /// <summary>
    /// 대화 텍스트
    /// </summary>
    [TextArea] public string TalkText;

    /// <summary>
    /// 말하고 있는 사람 텍스트
    /// </summary>
    public Sprite TalkSprite;

}

[CreateAssetMenu(menuName = "Contents/TalkData")]
public class TalkDataSO : ScriptableObject
{

    [field:SerializeField] public List<TalkData> TalkDatas { get; private set; } = new();

}