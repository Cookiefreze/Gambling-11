using NUnit.Framework;
using Unity.VisualScripting;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using Unity.Mathematics;
using UnityEditor;
using System.Security.Cryptography;
using System.Collections.Generic;

public class ticketReavealScript : MonoBehaviour
{public GameObject maskbrushPrefab;
public Collider2D collider2D;
public event Action ticketReaveal;
public List<GameObject> maskClone = new List<GameObject>();
private Vector3 mousePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
            mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); 
            mousePosition.z = 0;
        
        
        if(Input.GetMouseButton(0) == true && collider2D.OverlapPoint(mousePosition))
        {

        GameObject clone = Instantiate(maskbrushPrefab,mousePosition,Quaternion.identity);
        maskClone.Add(clone);
            
        }




        else
        {
            if (maskbrushPrefab != null)
            {
                foreach(GameObject clone in maskClone){
                    if(clone != null)
                    {
                        Destroy(clone);
                    }
                    
                }

                ticketReaveal?.Invoke();

            }
        }
        {

            
        }

        
    }

}
