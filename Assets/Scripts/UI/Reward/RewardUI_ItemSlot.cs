using Item;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RewardUI_ItemSlot : UIElement
{

    [SerializeField] private Image _spriteImage;

    public void SetUp(ItemData data)
    {

        _spriteImage.sprite = data.ItemSprite;

    }

}