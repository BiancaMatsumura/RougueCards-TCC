using RougueCards.Attributes;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int playerID;
    public int maxHealth = 100;
    public int currentHealth;

    public event Action<int, int, int> OnHealthChanged;
    public event Action OnDeath;
    public event Action OnHit;

    public PlayerStats pStats;
    public PlayerStats lastAttacker;
    public bool _isDead = false;
    public bool isInvincible = false;

    //Animation
    private Animator anim;
    private PopusManager popusManager;

    private PlayerBuffs buffs;
    private float regenBuffer;

    void Update()
    {
        if (!CompareTag("Player")) return;
        if (pStats == null || _isDead || currentHealth >= maxHealth) return;

        regenBuffer += pStats.stats.HPRegen.Value * Time.deltaTime;
        if (regenBuffer >= 1f)
        {
            int amount = (int)regenBuffer;
            regenBuffer -= amount;
            Heal(amount);
        }
    }

    void Awake()
    {
        pStats = GetComponentInParent<PlayerStats>();
        if (pStats != null) buffs = pStats.GetComponent<PlayerBuffs>();
        if (currentHealth <= 0) currentHealth = maxHealth;
    }

    void Start()
    {
        popusManager = FindFirstObjectByType<PopusManager>();
        anim = GetComponent<Animator>();
        GameOverWatcher.Instance?.RegisterPlayer(this);

        if (pStats != null)
            RefreshMaxHP();

        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
    }

    public void ForceRefresh()
    {
        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
    }
    public void TakeDamage(int amount, PlayerStats attacker = null)
    {
        if (_isDead || isInvincible)
        {
            return;
        }

        if (attacker != null)
            lastAttacker = attacker;

        // Golpe mortal: só quando o alvo é inimigo (sem PlayerStats) e não é boss
        if (pStats == null
            && attacker != null
            && attacker.TryGetComponent(out PlayerBuffs atkBuffs)
            && atkBuffs.HasOneHitKill)
        {
            bool isBoss = TryGetComponent(out Enemy enemy) && enemy.IsBoss;
            if (!isBoss) amount = currentHealth;
        }

        if (pStats != null)
        {
            float evasionChance = pStats.stats.Evasion.Value;
            if (UnityEngine.Random.Range(0f, 100f) < evasionChance)
            {
                Debug.Log($"[Health] Player {playerID} ESQUIVOU!");
                return;
            }

            float armorValue = pStats.stats.Armor.Value;
            amount = Mathf.Max(1, amount - (int)armorValue);

            if (buffs != null)
            {
                if (buffs.TryBlockWithShield()) return;
                if (buffs.TryRedirectDamage(amount, pStats)) return;
            }
        }


        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
        OnHit?.Invoke();
        if (attacker != null)
        {
            popusManager.POPUP(this.gameObject.transform.position, amount, 0);
        }
        if (currentHealth <= 0) Die();

    }

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;



        lastAttacker?.AddKill();

        var downed = GetComponent<DownedState>();
        if (downed != null)
        {
            downed.OnDownedExpired += () => { OnDeath?.Invoke(); gameObject.SetActive(false); };
            downed.EnterDownedState();
        }
        else
        {
            OnDeath?.Invoke();
            //gameObject.SetActive(false);
        }

        if (anim != null) { anim.Play("Die"); }
    }

    public void RefreshMaxHP()
    {
        if (pStats != null)
        {
            int oldMax = maxHealth;
            maxHealth = (int)pStats.stats.MaxHP.Value;

            if (maxHealth > oldMax && oldMax != 0)
                currentHealth += (maxHealth - oldMax);

            currentHealth = Mathf.Min(currentHealth, maxHealth);

            OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);

            if (playerID > 0)
            {
                //Debug.Log($"[Health] Player {playerID} MaxHP sincronizado: {maxHealth}");
            }
        }
    }

    public void FullHeal()
    {
        if (_isDead)
        {
            return;
        }
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
    }

    public void Heal(int amount)
    {
        if (_isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
    }

    public void Kill()
    {
        if (_isDead)
        {
            return;
        }
        currentHealth = 0;
        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
        Die();
    }

    public void Revive(float hpPercent)
    {
        _isDead = false;
        currentHealth = (int)(maxHealth * hpPercent);
        OnHealthChanged?.Invoke(playerID, currentHealth, maxHealth);
        if (anim != null) { anim.Play("Revived"); }

    }
}