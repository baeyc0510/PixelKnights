/*
* Class: AddressTable
* Author: 최대원
* Created: 2024년 05월 29일 수요일
* Description: Addressable의 주소 포멧을 관리하는 클래스
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AddressTable
{

    public const string EmptyEvent = "EmptyEvent";

    /// <summary>
    /// 사운드 소스 주소를 가져오기
    /// </summary>
    /// <param name="soundName"></param>
    /// <returns></returns>
    public static string SoundAddress(string soundName)
    {

        return $"Sound_{soundName}";

    }

}
