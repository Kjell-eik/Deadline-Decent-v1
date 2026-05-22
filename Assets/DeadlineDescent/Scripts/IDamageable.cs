using UnityEngine;

namespace DeadlineDescent
{
    public interface IDamageable
    {
        bool IsAlive { get; }

        void TakeDamage(int amount, Vector2 hitDirection);
    }
}
