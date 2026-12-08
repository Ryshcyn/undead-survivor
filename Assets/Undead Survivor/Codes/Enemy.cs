using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// Controls pooled enemy chasing, hit knockback, elite stat scaling, and death rewards.
/// </summary>
public class Enemy : MonoBehaviour
{
    public float speed;
    public float health;
    public float maxHealth;
    public RuntimeAnimatorController[] animCon;
    public Rigidbody2D target;
    bool isLive = true;
    Rigidbody2D rigid;
    Collider2D coll;
    SpriteRenderer spriter;
    Animator anim;
    WaitForFixedUpdate wait;


    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        spriter = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        wait = new WaitForFixedUpdate();
    }

    void FixedUpdate()
    {
        if (!GameManager.instance.isLive)
        {
            return;
        }

        if (!isLive || anim.GetCurrentAnimatorStateInfo(0).IsName("Hit")) return;

        Vector2 dirVer = target.position - rigid.position;
        Vector2 nextVec = dirVer.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);
        rigid.linearVelocity = Vector2.zero;
    }

    void LateUpdate()
    {
        if (!GameManager.instance.isLive)
        {
            return;
        }

        if (!isLive) return;
        spriter.flipX = target.position.x < rigid.position.x;
    }

    void OnEnable()
    {
        target = GameManager.instance.player.GetComponent<Rigidbody2D>();
        isLive = true;
        coll.enabled = true;
        rigid.simulated = true;
        spriter.sortingOrder = 2;
        anim.SetBool("Dead", false);
        health = maxHealth;
    }

    public bool isElite;

    /// <summary>Initializes a standard enemy instance from wave spawn data.</summary>
    /// <param name="data">Interpolated wave stats for this enemy.</param>
    public void Init(SpawnData data)
    {
        Init(data, false, 1f, 1f, 1f);
    }

    /// <summary>Initializes an enemy instance with optional elite multipliers and tinting.</summary>
    /// <param name="data">Base or interpolated wave stats.</param>
    /// <param name="elite">Whether to spawn this enemy as an elite variant.</param>
    /// <param name="healthMult">Maximum health multiplier applied when <paramref name="elite"/> is true.</param>
    /// <param name="speedMult">Movement speed multiplier applied when <paramref name="elite"/> is true.</param>
    /// <param name="sizeMult">Local scale multiplier applied when <paramref name="elite"/> is true.</param>
    public void Init(SpawnData data, bool elite, float healthMult, float speedMult, float sizeMult)
    {
        anim.runtimeAnimatorController = animCon[data.spriteType];
        speed = data.speed;
        maxHealth = data.health;
        health = data.health;

        isElite = elite;
        if (isElite)
        {
            maxHealth = Mathf.RoundToInt(data.health * healthMult);
            health = maxHealth;
            speed = data.speed * speedMult;
            transform.localScale = Vector3.one * sizeMult;
            spriter.color = new Color(1f, 0.5f, 0.5f); // 红色色调标识精英
        }
        else
        {
            transform.localScale = Vector3.one;
            spriter.color = Color.white;
        }
    }

    //受到伤害
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Bullet") || !isLive)
            return;

        health -= collision.GetComponent<Bullet>().damage;
        StartCoroutine(Knockback());

        if (health > 0)
        {
            // live , hit action
            anim.SetTrigger("Hit");
            AudioManager.instance.PlaySfx(AudioManager.Sfx.Hit);
        }
        else
        {
            isLive = false;
            coll.enabled = false;
            rigid.simulated = false;
            spriter.sortingOrder = 1;
            anim.SetBool("Dead", true);
            GameManager.instance.kill++;
            // 精英敌人给3倍经验
            int expCount = isElite ? 3 : 1;
            for (int i = 0; i < expCount; i++)
                GameManager.instance.GetExp();
            if (GameManager.instance.isLive)
                AudioManager.instance.PlaySfx(AudioManager.Sfx.Dead);

        }
    }

    // 击退
    IEnumerator Knockback()
    {
        yield return wait;
        Vector3 playerPos = GameManager.instance.player.transform.position;
        Vector3 dirVec = transform.position - playerPos;
        rigid.AddForce(dirVec.normalized * 3, ForceMode2D.Impulse);
    }

    void Dead()
    {
        gameObject.SetActive(false);

    }

}
