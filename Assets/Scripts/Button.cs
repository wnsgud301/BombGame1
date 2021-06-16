using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    // Start is called before the first frame update
    public void Reset()
    {
        SceneManager.LoadScene("Desert");
    }

    // Update is called once per frame
    public void Quit()
    {
        Application.Quit();
   }
}
