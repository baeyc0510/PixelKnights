/*
* Class: QuestReward
* Author: �ִ��
* Created: 2024�� 4�� 14�� �Ͽ���
* Description: ����Ʈ�� ���� ���� ����
*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuestReward : ScriptableObject
{

    /// <summary>
    /// 퀘스트 보상 부여
    /// </summary>
    public abstract void GiveReward();

}
