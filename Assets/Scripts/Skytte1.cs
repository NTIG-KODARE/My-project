using Unity.VisualScripting;
using UnityEngine;

public class Skytte1 : MonoBehaviour
{

    public GameObject bullet;
    public Transform bulletTreansform;
    public bool canFire;
    private float timer;
    public float timeBetweenFiring;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(!canFire)
        {
            timer += Time.deltaTime;
            if(timer > timeBetweenFiring)
            {
                canFire = true;
                timer = 0;
            }
        }

            if (Input.GetMouseButton(0) && canFire)
            {
                canFire = false;
            Instantiate(bullet, bulletTreansform.position, Quaternion.identity);
            
            
            }
    }
}
