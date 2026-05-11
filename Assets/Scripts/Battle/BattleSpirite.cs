using UnityEngine;
public class BattleSpirite
{
    public SpiriteData data;
    public int currentHealth;
    public int currentDefense;
    public int speed;
    

    public bool IsAlive => currentHealth > 0;

    public BattleSpirite(SpiriteData SpiriteData)
    {
        data = SpiriteData;
        currentHealth = SpiriteData.maxHealth;
        currentDefense = SpiriteData.defense;
        speed = SpiriteData.speed;
    }

    public void TakeDamage(int damage)
    {
        Au.Instance.playAttack();
        int true_damage = Mathf.Max(0, damage - currentDefense);
        if (true_damage > 0)
        {
            currentHealth = Mathf.Max(0, currentHealth - true_damage);
        }
    }

    public void Heal(int healAmount)
    {
        Au.Instance.playHeal();
        currentHealth = Mathf.Min(data.maxHealth, currentHealth + healAmount);
    }
}