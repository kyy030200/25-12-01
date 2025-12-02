using UnityEngine;

namespace GameBattleDefine
{
    //캐릭터의 성격
    public enum Personality
    { 
        None,
        Brave,      //용감
        Lively,     //활발
        Calm,       //냉정
        Stubborn,   //독립
        Gentle      //온화
    
    }

    //전투 중 상태
    public enum Condition
    { 
        Normal,
        Sturnned,
        Dead,
    }

    //전술(특수 행동패턴 프리셋)
    public enum Strategy
    { 
        Default,        //기본형
        Rush,           //돌격
        Link,           //연계
        Forcus,         //집중
        Survive,        //생존
        Retreat,        //후퇴
        Guard,          //수호
        Maintenance,    //유지
        Balance,        //밸런스
        Cooperation,    //협동
        Continuing,     //지속
        Avoid,          //회피
        Weaken,         //약화
    }

    //기본 행동 타입
    public enum ActionType
    { 
        Idle,
        NormalAttack,
        Skill,
        Evade,
        AdjustDistance,
        Ultimate,
        AssistAttack,
        KeepCurseBuff,
        ChangeTarget,
        Wait
    }

    //진형
    public enum Side
    { 
        Player,
        Enemy
    }

    public enum Position
    { 
        Front,
        Back,
        Support
    }

    //이동
    public enum MoveState
    {
        None,
        ToTarget,
        Back
    }

    public enum BattleState
    { 
        Ready,
        Fighting,
        Finished
    }

    public enum Grade
    {
        A,
        S   
    }
    public enum ElementType
    {
        Neutral,
        Fire,
        Water,
        Wind
    }
    public enum BehaviorPattern
    {
        Default,
        FocusFront,     // 전열 우선
        FocusBack,      // 후열 우선
        FocusLowestHP   // 체력 낮은 적 우선
    }

    public enum SkillKind
    {
        SingleAttack,
        MultyAttack,
        TeamShield,
        Debuff,
        MyHeal,
        BloodSucking,
        Mybuff,
        BackMove,
        Teambuff,
        TeamHeal,
        Trap,
        KnockbackSlash,
        MarkEnemy,
        ShieldAlly
    }
}
