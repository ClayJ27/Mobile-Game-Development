using UnityEngine;
using UnityEngine.UI;

public class ButtonVisibility : MonoBehaviour
{

    public GameObject level1Button;
    public GameObject level2Button;
    public GameObject level3Button;
    public GameObject level4Button;
    public GameObject level5Button;
    public GameObject level6Button;
    public GameObject level7Button;
    public GameObject level8Button;
    public GameObject level9Button;
    public GameObject level10Button;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        if (data.level1Completed)
        {
            level2Button.SetActive(true);
        }
        if (data.level2Completed)
        {
            level3Button.SetActive(true);
        }
        if (data.level3Completed)
        {
            level4Button.SetActive(true);
        }
        if (data.level5Completed)
        {
            level6Button.SetActive(true);
        }
        if (data.level6Completed)
        {
            level7Button.SetActive(true);
        }
        if (data.level7Completed)
        {
            level8Button.SetActive(true);
        }
        if (data.level8Completed)
        {
            level9Button.SetActive(true);
        }
        if (data.level9Completed)
        {
            level10Button.SetActive(true);
        }
    }

}
