using UnityEngine;
using UnityEngine.UI;

public class EnemyTest : MonoBehaviour
{
    //Initial life
    public float enemyLife = 30;

    //Slider linked to enemy's life. 
    public Slider enemyLifeSlider;

    void Update()
    {
        //if the value on enemy's slider is different from current enemy's life, update the value. 
        if (enemyLifeSlider.value != enemyLife)
        {
            enemyLifeSlider.value = enemyLife;
        }
    }
}
