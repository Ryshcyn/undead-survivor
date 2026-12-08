using UnityEngine;

/// <summary>
/// Provides passive stat multipliers derived from the currently selected character ID.
/// </summary>
public class Character : MonoBehaviour
{
    /// <summary>Movement speed multiplier (+10% for speed-type character).</summary>
    public static float Speed
    {
        get
        {
            return GameManager.instance.playerId == 0 ? 1.1f : 1f;
        }
    }

    /// <summary>Melee orbital rotation speed multiplier (+10% for speed-type character).</summary>
    public static float WeaponSpeed
    {
        get
        {
            return GameManager.instance.playerId == 0 ? 1.1f : 1f;
        }
    }

    /// <summary>Ranged fire-interval multiplier (-10% cooldown for rapid-fire character).</summary>
    public static float WeaponRate
    {
        get
        {
            return GameManager.instance.playerId == 1 ? 0.9f : 1f;
        }
    }

    /// <summary>Global weapon damage multiplier (+20% for power-type character).</summary>
    public static float Damage
    {
        get
        {
            return GameManager.instance.playerId == 2 ? 1.2f : 1f;
        }
    }

    /// <summary>Bonus projectile/orbital count (+1 for multi-shot character).</summary>
    public static int Count
    {
        get
        {
            return GameManager.instance.playerId == 3 ? 1 : 0;
        }
    }
}
