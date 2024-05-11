/*
* Class: UI_EquipmentSlot
* Author: 최대원
* Created: 2024년 5월 11일 토요일
* Description: UI장비창 슬롯
*/

using System.Collections;
using System.Collections.Generic;
using UI.Inventory;
using UnityEngine;
using UnityEngine.UI;

public class UI_EquipmentSlot : UI_ItemSlot
{

    [SerializeField] private List<Sprite> _slotImages;
    private Image _baseImage;

    protected override void Awake()
    {

        base.Awake();

        _baseImage = transform.Find("Image_Slot").GetComponent<Image>();

    }

    protected override void OnSlotIdxChanged(int idx)
    {

        _baseImage.sprite = _slotImages[idx - 100];

    }

}
