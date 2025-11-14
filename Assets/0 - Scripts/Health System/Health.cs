using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    private int _currentHealth;

    private void Start()
    {
        _currentHealth = maxHealth;
    }

    public void OnDamageTaken(int damageAmount)
    {
        _currentHealth -= damageAmount;

        _currentHealth = Mathf.Clamp(_currentHealth, 0, maxHealth);

        // Do effects etc. here.
        
        if (_currentHealth == 0)
        {
            //Death logic here.
        }
    }
}
