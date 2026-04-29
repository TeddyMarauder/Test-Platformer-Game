using UnityEngine;

public class Spikes : MonoBehaviour
{
    private int damage = 2;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable victim = collision.GetComponent<IDamageable>();
        if(victim != null)
        {
            Debug.Log("Trafiony!");
            victim.TakeDamage(damage);
        }
        IKnockable knock = collision.GetComponent<IKnockable>();
        if(knock != null)
        {
            Debug.Log("Odrzut");
            knock.ApplyKnockback();
        }
    }
}
