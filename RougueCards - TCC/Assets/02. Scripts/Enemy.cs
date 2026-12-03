using System.Collections;
using RougueCards.Attributes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Controlador unificado do inimigo. 
/// Gerencia IA, Knockback e inicialização modular via EnemyData.
/// </summary>
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(DamageDealer))]
[RequireComponent(typeof(AudioSource))]
public class Enemy : MonoBehaviour
{
    [Header("Configurações de Dados")]
    [SerializeField] private EnemyData data;

    [SerializeField] private float CooldownBetwenSpawns = 0.5f;

    [Header("Configurações de Knockback")]
    [SerializeField] private float knockbackResistance = 5f;

    [Header("Slider de Vida")]
    [SerializeField] private Slider slideLife;

    private Knockback knockback;
    private Health health;
    private DamageDealer damageDealer;
    private EnemyXP enemyXP;
    private AudioSource audioSource;

    private Transform target;
    private float targetTimer;
    private Vector3 knockbackVelocity;
    private bool isKnockedBack;
    private bool isDying;
    private bool _initialized = false;
    private bool isstop = false;
    public bool IsBoss => data != null && data.isBoss;

    void Awake()
    {
        health = GetComponent<Health>();
        damageDealer = GetComponent<DamageDealer>();
        enemyXP = GetComponent<EnemyXP>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        if (health != null)
        {
            health.OnHit += HandleHitSound;
            health.OnDeath += HandleDeath;
        }
    }

    void OnDisable()
    {
        if (health != null)
        {
            health.OnHit -= HandleHitSound;
            health.OnDeath -= HandleDeath;
        }
    }

    void Start()
    {
        if (!_initialized && data != null)
        {
            Initialize(data);
        }
    }

    public void Initialize(EnemyData newData)
    {
        _initialized = true;
        data = newData;

        if (data.visualPrefab != null)
        {
            foreach (Transform child in transform)
            {
                if (child.CompareTag("Visual"))
                {
                    Destroy(child.gameObject);
                }
            }

            GameObject model = Instantiate(data.visualPrefab, transform);
            model.transform.localScale = Vector3.one * data.modelScale;
            model.tag = "Visual";

            Animator anim = model.GetComponent<Animator>();
            if (anim != null && data.animatorController != null)
            {
                anim.runtimeAnimatorController = data.animatorController;
            }

            slideLife = model.GetComponentInChildren<Slider>(true);
        }

        health.maxHealth = data.maxHealth;
        health.currentHealth = data.maxHealth;
        health.ForceRefresh();

        damageDealer.damage = data.damageToPlayer;

        if (enemyXP != null)
        {
            enemyXP.SetXPValue(data.xpValue);
        }

        SetupHealthSlider();
    }



    private void SetupHealthSlider()
    {
        if (slideLife == null)
        {
            return;
        }

        slideLife.minValue = 0;
        slideLife.maxValue = health.maxHealth;
        slideLife.value = health.currentHealth;

        health.OnHealthChanged += UpdateSlider;
    }

    private void UpdateSlider(int _, int current, int max)
    {
        if (slideLife != null)
        {
            slideLife.value = current;
        }
    }

    // SOM DE DANO
    private void HandleHitSound()
    {
        if (data == null || data.damageSound == null)
        {
            return;
        }

        audioSource.PlayOneShot(data.damageSound);
    }

    // MORTE (CORRIGIDO DEFINITIVAMENTE)
    private void HandleDeath()
    {
        if (isDying)
        {
            return;
        }

        isDying = true;

        if (data != null && data.isSpecialEnemy && health.lastAttacker != null)
        {
            health.lastAttacker.ReportFirstSpecialKill();
            AttributeMaestro.Instance?.RegisterSpecialEnemyKill(health.lastAttacker);
            GameObject.FindAnyObjectByType<PopusManager>().POPUPMensage(transform.position, $"Player {health.lastAttacker.playerID} is chosen next card!", 2);

        }

        StartCoroutine(DeathRoutine());
    }


    private System.Collections.IEnumerator DeathRoutine()
    {
        if (data != null && data.deathSound != null)
        {
            audioSource.PlayOneShot(data.deathSound);
            yield return new WaitForSeconds(data.deathSound.length);
        }

        Destroy(gameObject);
    }

    void Update()
    {
        FindClosestPlayer();
        StartCoroutine(HandleAI());
        if (target != null)
        {
            if (!isstop)
            {
                Vector3 dir = (target.position - transform.position).normalized;
                transform.position += dir * data.speed * Time.deltaTime;

                if (dir != Vector3.zero)
                {
                    Quaternion rot = Quaternion.LookRotation(dir);
                    transform.rotation =
                        Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * 5f);
                }

            }
        }
        else { Debug.LogWarning("No target assign waiting"); }

    }



    private IEnumerator HandleAI()
    {
        while (true)
        {

            if (data == null)
            {
                yield return false;
                Debug.LogError("Sem data");
            }


            yield return new WaitForSeconds(CooldownBetwenSpawns);
            FindClosestPlayer();

            if (target == null)
            {
                yield return false;
                Debug.LogError("Sem target");
            }


        }
    }



    private void FindClosestPlayer()
    {
        var players = GameObject.FindGameObjectsWithTag("Player");

        float minDist = Mathf.Infinity;
        Transform closest = null;

        foreach (var p in players)
        {
            if (!p.activeInHierarchy)
            {
                continue;
            }

            if (p.GetComponent<DownedState>()?.IsDowned == true)
            {
                continue;
            }

            float dist = Vector3.Distance(transform.position, p.transform.position);

            if (dist < minDist)
            {
                minDist = dist;
                closest = p.transform;
            }
        }

        target = closest;
    }
    public void SwichEnemyMove(bool IsStop)
    {
        if (IsStop)
        {
            if (isstop) { StartCoroutine(HandleAI()); }
            isstop = true;
        }
        else
        {
            StopCoroutine(HandleAI());
            isstop = false;
        }
    }

    private Coroutine freezeRoutine;

    public void FreezeFor(float seconds)
    {
        // Se já estava congelado, reinicia o tempo em vez de empilhar coroutines
        if (freezeRoutine != null)
        {
            StopCoroutine(freezeRoutine);
        }

        freezeRoutine = StartCoroutine(FreezeRoutine(seconds));
    }

    private IEnumerator FreezeRoutine(float seconds)
    {
        isstop = true;
        yield return new WaitForSeconds(seconds);
        isstop = false;
        freezeRoutine = null;
    }
}