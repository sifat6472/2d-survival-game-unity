using UnityEngine;

/// <summary>
/// Handles saving and loading enemy states so that enemies
/// already killed don't reappear after loading the game.
/// </summary>
public class EnemyManager : MonoBehaviour
{
    /// <summary>
    /// Loads all enemy states by checking PlayerPrefs for each enemy's ID.
    /// If an enemy is marked dead, it is destroyed.
    /// </summary>
    public void LoadEnemyStates()
    {
        // Find all enemies in the current scene
        PatrolEnemy[] enemies = FindObjectsOfType<PatrolEnemy>();

        foreach (PatrolEnemy enemy in enemies)
        {
            // If this enemy's ID has a death flag saved, destroy it
            if (PlayerPrefs.GetInt("EnemyDead_" + enemy.enemyID, 0) == 1)
            {
                Destroy(enemy.gameObject);
            }
        }
    }
}
