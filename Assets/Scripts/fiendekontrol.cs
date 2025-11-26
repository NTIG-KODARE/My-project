using UnityEngine;
using System.Security.Cryptography;

public class fiendekontrol : MonoBehaviour
{
    [SerializeField]
    float speed;
    

    

    [SerializeField]
    //GameObject boomPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector2 newPos = new();
        newPos.x = Random.Range(-12f, 12f);
        newPos.y = Random.Range(-6f, 6f);
        //newPos.x = Random.Range(-11f, 11f);
        //newPos.y = Random.Range(-7f, 67f);
        if(newPos.x >= -10 && newPos.x <= 10f && newPos.y >= -5 && newPos.y <= 5)
        {
            
        } else
        {
            transform.position = newPos;
        }
        

       
       
            
        
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        //GameObject e = Instantiate(boomPrefab, transform.position, Quaternion.identity);
        //Destroy(e.gameObject, 0.3f);
        //Destroy(this.gameObject);


                    Destroy(this.gameObject);

            //Vector2 newPos = new();
            //newPos.x = Random.Range(-10f, -12f);
            //newPos.y = Random.Range(-12f, -10f);

            //transform.position = newPos;
        
    }
}
