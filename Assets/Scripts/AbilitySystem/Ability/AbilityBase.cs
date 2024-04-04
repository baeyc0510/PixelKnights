/*
 * Class: AbilityBase
 * Author: Yuchan Bae
 * Created: 2024년 4월 4일 목요일
 * Description: 모든 어빌리티의 Base 클래스
 */

using System;
using AbilitySystem;
using Character;
using UnityEngine;
using Utils;
using Utils.GameplayTags;

public enum EAbilityInstancingPolicy
{
    InstancePerCharacter,
    InstancePerActivation
}

public class AbilityBase : MonoBehaviour
{
    private static int s_idGenerator = 0;
    public int InstanceId { get; private set; }
    public string AbilityName = String.Empty;
    
    public Sprite icon;

    private AbilitySystemComponent _ownerASC;
    public AbilitySystemComponent SourceASC
    {
        get { return _ownerASC; }
    }
    private CharacterBase _ownerCharacter;
    public CharacterBase SourceCharacter
    {
        get { return _ownerCharacter; }
    }

    private AbilitySpec _abilitySpec;
    public AbilitySpec Spec
    {
        get { return _abilitySpec; }
    }
    
    private bool _isEnabled = false;
    public bool IsEnabled
    {
        get { return _isEnabled; }
    }

    public GameplayTagContainer AbilityTags = new GameplayTagContainer();
    
    public EAbilityInstancingPolicy InstancingPolicy = EAbilityInstancingPolicy.InstancePerActivation;

    private void Awake()
    {
        InstanceId = ++s_idGenerator;
    }

    // ASC와 캐릭터 정보를 저장
    private void Init(AbilitySystemComponent ownerASC, AbilitySpec spec)
    {
        _ownerASC = ownerASC;
        _ownerCharacter = _ownerASC.OwnerCharacter;
        _abilitySpec = spec;
    }

    // AbilitySystemComponent에 어빌리티가 부여된 후 호출되어 Init함수 실행
    public virtual void OnGrantedAbility(AbilitySystemComponent ownerASC, AbilitySpec spec)
    {
        Init(ownerASC,spec);
    }
    
    public void ActivateAbility()
    {
        if (SourceASC == null)
        {
            return;
        }
        _isEnabled = true;
        
        OnActivateAbility();
    }

    // 어빌리티의 실행 동작의 구현
    protected virtual void OnActivateAbility()
    {
        
    }
    
    // 어빌리티를 종료, 명시적으로 호출되어야 함
    public void EndAbility()
    {
        OnEndAbility();
        Internal_EndAbility();
    }
    
    // 어빌리티 종료 동작의 구현
    protected virtual void OnEndAbility()
    {
        
    }

    // OnEndAbility 작업 후 호출되어, 어빌리티 오브젝트를 삭제 
    internal void Internal_EndAbility()
    {
        _isEnabled = false;

        SourceASC.ActivedAbilities.Remove(Spec);
        
        // 실행 당 인스턴스인 경우 어빌리티가 종료되면 어빌리티 오브젝트 삭제
        if (InstancingPolicy == EAbilityInstancingPolicy.InstancePerActivation)
        {
            GameplayLibrary.Destroy(gameObject);
        }
    }
    
    // 어빌리티 실행을 취소시키고 유발자를 전달 받음
    public void CancelAbility(SceneObject instigator)
    {
        OnCanceledAbility(instigator);
        EndAbility();
    }
    
    // 어빌리티 실행 취소 동작의 구현
    protected virtual void OnCanceledAbility(SceneObject instigator)
    {
        
    }
    
    // Id를 기반으로 GetHashCode 오버라이드
    public override int GetHashCode()
    {
        return InstanceId;
    }

    // Id를 기반으로 Equals 오버라이드
    public override bool Equals(object obj)
    {
        if (obj is AbilityBase other)
        {
            return this.InstanceId == other.InstanceId;
        }
        return false;
    }
}
