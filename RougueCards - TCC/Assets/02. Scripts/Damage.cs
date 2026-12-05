using RougueCards.Attributes;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Damage : MonoBehaviour
{
    public int damage = 20;
    [SerializeField] private PlayerStats pStats;
    public Collider principleCollider;
    [SerializeField] private float frametime = 0.2f;
    [SerializeField] private float KnockForceTest;
    public float delay;
    private Shooter shooter;
    void Awake()
    {
        pStats = GetComponentInParent<PlayerStats>();
        
        shooter = GetComponentInParent<Shooter>();
    }

   /* void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Enemy"))
        {
            var health = other.GetComponent<Health>();
            var knock = other.GetComponent<Knockback>();
            var enemy = other.GetComponent<Enemy>();
            StartCoroutine(knock.ApplyKnockbackPerson(other.gameObject.transform.position - gameObject.transform.position, 1.9f, 0.3f));
            if (health != null)
                health.TakeDamage(damage, pStats);
        
            else { Debug.Log("enemy n�o encontrado"); }
        }
    }*/

    void OnTriggerEnter(Collider other)
    {
        DamageC(other);
    }
    void OnTriggerStay(Collider other)
    {
        DamageS(other);
    }

    void DamageS(Collider other)
    {
          if (other.CompareTag("Enemy"))
        {
            var health = other.GetComponent<Health>();
            var knock = other.GetComponent<Knockback>();
            var enemy = other.GetComponent<Enemy>();
            if (health != null)
                health.TakeDamage(damage, pStats);
        
            else { Debug.Log("enemy n�o encontrado"); }
        }
    }
     void DamageC(Collider other)
    {
          if (other.CompareTag("Enemy"))
        {
            var health = other.GetComponent<Health>();
            var knock = other.GetComponent<Knockback>();
            var enemy = other.GetComponent<Enemy>();
            StartCoroutine(knock.ApplyKnockbackPerson(other.gameObject.transform.position - gameObject.transform.position, 1.9f, 0.3f));
            if (health != null)
                health.TakeDamage(damage, pStats);
        
            else { Debug.Log("enemy n�o encontrado"); }
        }
    }
    public void ColiderBlink() 
    {
        StartCoroutine(FastReturn());

    }
    IEnumerator FastReturn() 
    {
        yield return new WaitForSeconds(delay);
        principleCollider.enabled = true;
        yield return new WaitForSeconds(frametime);
        principleCollider.enabled = false;
    }

}
