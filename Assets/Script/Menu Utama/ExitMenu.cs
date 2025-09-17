using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitMenu : MonoBehaviour
{
    public Canvas start;
    public Button exit;

    public void Keluar()
    {
        Application.Quit();
    }
    
}