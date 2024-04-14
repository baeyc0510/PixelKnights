/*
 * Class: PlayerQuestData
 * Author: 최대원
 * Created: 2024년 4월 14일 일요일
 * Description: 플레이어 퀘스트 데이터(수주한 퀘스트, 클리어한 퀘스트등)
 */

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerQuestData
{

    /// <summary>
    /// 클리어한 퀘스트들의 이름
    /// </summary>
    public List<string> ClearQuests;

    /// <summary>
    /// 현재 수주중인 퀘스트의 이름
    /// </summary>
    public List<string> ReceivedQuests;

}
