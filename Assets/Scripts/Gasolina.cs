using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Gasolina : MonoBehaviour
{
    public Image gasol;

    // Update is called once per frame
    void Update()
    {
        gasol.fillAmount -= Input.GetAxis("Horizontal") / 1000f;
    }

    public void AddFuel()
    {
        gasol.fillAmount += 0.3f;
    }
}
