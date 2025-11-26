using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class SpelareKontroller : MonoBehaviour
{

    [SerializeField]
    float speed = 3.3f;

    [SerializeField]
    GameObject skottPrefab;

    //float tidSedanSenastSkott = 0;
    [SerializeField]
    //float tidMellanSkott = 0.5f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    void Update()
    {


        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        Vector3 movement = Vector2.right * inputX
                         + Vector2.up * inputY;

        transform.position += movement * Time.deltaTime * speed;

        if (Input.GetKeyDown(KeyCode.LeftShift) == true)
        {
            speed = 7f;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift) == true)
        {
            speed = 3.3f;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
            SceneManager.LoadScene("gameover");
        
    }
}
