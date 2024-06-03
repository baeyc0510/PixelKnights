namespace Character
{
    // FSM 패턴에 사용되는 캐릭터 State
    public enum ECharacterState
    {
        None,
        Idle,
        Walk,
        Jump,
        Attack,
        Hurt,
        Die,
        Sleep
    }
}