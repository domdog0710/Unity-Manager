using UnityEngine;

public class UnityManager : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        Quit();
    }

    private void Quit()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}