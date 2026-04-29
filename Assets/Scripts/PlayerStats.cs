using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{

    public static PlayerStats Instance { get; private set; }
    public int coins;
    public int health;
    public int maxHealth;

    void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coins = 0;
        maxHealth = 10;
        health = maxHealth;
        //aktualizacja UI
        UIManager.Instance.UpdateHealth();
        UIManager.Instance.UpdateMaxHealth();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            health = 0;
            Die();
        }
        UIManager.Instance.UpdateHealth();
    }

    private void Die()
    {
        Debug.Log("Zdechłeś");
        UIManager.Instance.ShowDeathPanel();
    }
}
