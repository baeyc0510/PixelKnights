
public class GameplayTags
{
    private static GameplayTags _instance;

    public static GameplayTags Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Managers.GameplayTagDefs;
            }

            return _instance;
        }
    }
    private GameplayTagBase _Abc = new GameplayTagBase();
    public GameplayTagBase Abc => _Abc;
    private GameplayTagBase _Abc_Def = new GameplayTagBase();
    public GameplayTagBase Abc_Def => _Abc_Def;
    private GameplayTagBase _Abc_Def_Ghi = new GameplayTagBase();
    public GameplayTagBase Abc_Def_Ghi => _Abc_Def_Ghi;
    private GameplayTagBase _Ability = new GameplayTagBase();
    public GameplayTagBase Ability => _Ability;
    private GameplayTagBase _Ability_Active = new GameplayTagBase();
    public GameplayTagBase Ability_Active => _Ability_Active;
    private GameplayTagBase _Ability_Active_Jump = new GameplayTagBase();
    public GameplayTagBase Ability_Active_Jump => _Ability_Active_Jump;
    private GameplayTagBase _StatusEffect = new GameplayTagBase();
    public GameplayTagBase StatusEffect => _StatusEffect;
    private GameplayTagBase _StatusEffect_Poison = new GameplayTagBase();
    public GameplayTagBase StatusEffect_Poison => _StatusEffect_Poison;

    public GameplayTags()
    {
        Abc.ParentTag = null;
        Abc_Def.ParentTag = Abc;
        Abc_Def_Ghi.ParentTag = Abc_Def;
        Ability.ParentTag = null;
        Ability_Active.ParentTag = Ability;
        Ability_Active_Jump.ParentTag = Ability_Active;
        StatusEffect.ParentTag = null;
        StatusEffect_Poison.ParentTag = StatusEffect;

    }
}
