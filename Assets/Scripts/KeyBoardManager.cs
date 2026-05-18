using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyBoardManager : MonoBehaviour
{
    public Key[] keys;

    // Start is called before the first frame update
    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
        if (keys.Length > 0)
        {
            int teclaAleatoria = Random.Range(0, keys.Length);

            Destroy(keys[teclaAleatoria].gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
