using UnityEngine;

public enum AbilityType
{
    Cooldown,
    AttackPierce,
    ShotgunPierce,
    DamageAdd,
    DamagePercent,
    MoveSpeed,
    MaxHp
}

// 이번 판에서 레벨업으로 고른 능력을 모아 둔다.
// static이라서 씬이 바뀌어도 이어지고, 로비로 돌아갈 때 GameManager가 Reset을 불러서 지운다.
public class PlayerAbilities
{
    public static PlayerAbilities Current = new PlayerAbilities();

    public bool attackPierce = false;
    public bool shotgunPierce = false;

    // 처음 값에 곱하는 배율. 1이면 그대로다.
    public float cooldownRate = 1f;
    public float damageRate = 1f;
    public float moveSpeedRate = 1f;
    public float maxHpRate = 1f;

    // 처음 공격력에 더하는 값
    public float damageAdd = 0f;

    public static void Reset()
    {
        Current = new PlayerAbilities();
    }

    public void Add(AbilityType type, float value)
    {
        switch (type)
        {
            // 쿨타임은 지금 값에서 줄어든다. 처음 값에서 계속 빼면 여러 번 골랐을 때 0이 된다.
            case AbilityType.Cooldown:
                cooldownRate *= 1f - value / 100f;
                break;

            case AbilityType.AttackPierce:
                attackPierce = true;
                break;

            case AbilityType.ShotgunPierce:
                shotgunPierce = true;
                break;

            case AbilityType.DamageAdd:
                damageAdd += value;
                break;

            case AbilityType.DamagePercent:
                damageRate += value / 100f;
                break;

            case AbilityType.MoveSpeed:
                moveSpeedRate += value / 100f;
                break;

            case AbilityType.MaxHp:
                maxHpRate += value / 100f;
                break;
        }
    }

    // 관통은 한 번 고르면 끝이라서, 이미 있으면 다시 나오지 않는다.
    public bool CanPick(AbilityType type)
    {
        if (type == AbilityType.AttackPierce)
            return !attackPierce;

        if (type == AbilityType.ShotgunPierce)
            return !shotgunPierce;

        return true;
    }

    public float GetDamage(float baseDamage)
    {
        return (baseDamage + damageAdd) * damageRate;
    }

    public int GetMaxHp(int baseMaxHp)
    {
        return Mathf.RoundToInt(baseMaxHp * maxHpRate);
    }
}
