using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameplayLibrary
{
    public static float GetAnimLength(GameObject inObject, string animationName)
    {
        Animator animator = inObject.GetComponentInChildren<Animator>();
        
        // 애니메이션 클립 길이를 반환
        RuntimeAnimatorController ac = animator.runtimeAnimatorController;
        foreach (AnimationClip clip in ac.animationClips)
        {
            if (clip.name == animationName)
            {
                return clip.length;
            }
        }
        return 0;
    }
}
