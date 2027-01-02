using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string level_select = "LevelSelect";
    [SerializeField] private string test_level = "TestLevel";
    [SerializeField] private string level_1 = "Level 1";
    [SerializeField] private string level_2 = "Level 2";
    [SerializeField] private string level_3 = "Level 3";
    [SerializeField] private string level_4 = "Level 4";
    [SerializeField] private string level_5 = "Level 5";
    [SerializeField] private string level_6 = "Level 6";
    [SerializeField] private string level_7 = "Level 7";
    [SerializeField] private string level_8 = "Level 8";
    [SerializeField] private string level_9 = "Level 9";
    [SerializeField] private string level_10 = "Level 10";
    [SerializeField] private string endless_mode = "Endless Mode";
    [SerializeField] private string title_screen = "TitleScreen";
    [SerializeField] private string credits_screen = "CreditsScreen";
    [SerializeField] private string settings_screen = "Settings";


    public void LevelSelect()
    {
        SceneManager.LoadScene(level_select); //Loads the level select screen
    }


    public void TestLevel()
    {
        SceneManager.LoadScene(test_level); //Loads the test level
    }


    public void Level1()
    {
        SceneManager.LoadScene(level_1); //Loads the first level
    }


    public void Level2()
    {
        SceneManager.LoadScene(level_2); //Loads the second level
    }


    public void Level3()
    {
        SceneManager.LoadScene(level_3); //Loads the third level
    }


    public void Level4()
    {
        SceneManager.LoadScene(level_4); //Loads the fourth level
    }


    public void Level5()
    {
        SceneManager.LoadScene(level_5); //Loads the fifth level
    }


    public void Level6()
    {
        SceneManager.LoadScene(level_6); //Loads the sixth level
    }


    public void Level7()
    {
        SceneManager.LoadScene(level_7); //Loads the seventh level
    }


    public void Level8()
    {
        SceneManager.LoadScene(level_8); //Loads the eighth level
    }


    public void Level9()
    {
        SceneManager.LoadScene(level_9); //Loads the ninth level
    }


    public void Level10()
    {
        SceneManager.LoadScene(level_10); //Loads the tenth level
    }


    public void EndlessMode()
    {
        SceneManager.LoadScene(endless_mode); //Loads the endless level
    }


    public void TitleScreen()
    {
        SceneManager.LoadScene(title_screen); //Loads the title screen
    }


    public void CreditsScreen()
    {
        SceneManager.LoadScene(credits_screen); //Loads the credits screen
    }


    public void SettingsScreen()
    {
        SceneManager.LoadScene(settings_screen); //Loads the settings screen
    }

}
//Scripting help from https://www.youtube.com/watch?v=gSfdCke3684