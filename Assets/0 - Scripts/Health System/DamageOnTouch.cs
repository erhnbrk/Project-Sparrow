using System;
using UnityEngine;

namespace UnityTemplateProjects.Health_System
{
    public class DamageOnTouch : MonoBehaviour
    {
        [SerializeField] private int damageAmount = 10;
        
        private void OnCollisionEnter(Collision other)
        {
            Health health = other.gameObject.GetComponent<Health>();
            if (health)
            {
                health.OnDamageTaken(damageAmount);
            }
        }
    }
}