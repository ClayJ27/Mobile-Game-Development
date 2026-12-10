using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
//Save implementation help from https://www.youtube.com/watch?v=XOjd_qU2Ido&t=40s
{
    public bool level1Completed; 
    public bool level2Completed;
    public bool level3Completed;
    public bool level4Completed;
    public bool level5Completed;
    public bool level6Completed;
    public bool level7Completed;
    public bool level8Completed;
    public bool level9Completed;
    public bool level10Completed;
    private Scene currentScene;
    public string sceneName;
    public int frameTarget = 30;


    void Start()
    {
        currentScene = SceneManager.GetActiveScene();
        sceneName = currentScene.name;
        loadData();
    }


    void OnTriggerEnter2D(Collider2D other) // Checks if the player has passed the goal
    {
        if (other.CompareTag("Goal"))
        {
            levelChecker();
        }

    }


    public void levelChecker()
    {
        if (sceneName == "Level 1")
        {
            level1Completed = true;
        }
        else if (sceneName == "Level 2")
        {
            level2Completed = true;
        }
        else if (sceneName == "Level 3")
        {
            level3Completed = true;
        }
        else if (sceneName == "Level 4")
        {
            level4Completed = true;
        }
        else if (sceneName == "Level 5")
        {
            level5Completed = true;
        }
        else if (sceneName == "Level 6")
        {
            level6Completed = true;
        }
        else if (sceneName == "Level 7")
        {
            level7Completed = true;
        }
        else if (sceneName == "Level 8")
        {
            level8Completed = true;
        }
        else if (sceneName == "Level 9")
        {
            level9Completed = true;
        }
        else if (sceneName == "Level 10")
        {
            level10Completed = true;
        }
        saveData();
    }


    public void saveData()
    {
        SaveSystem.SavePlayer(this);
    }

    public void loadData()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        level1Completed = data.level1Completed;
        level2Completed = data.level2Completed;
        level3Completed = data.level3Completed;
        level4Completed = data.level4Completed;
        level5Completed = data.level5Completed;
        level6Completed = data.level6Completed;
        level7Completed = data.level7Completed;
        level8Completed = data.level8Completed;
        level9Completed = data.level9Completed;
        level10Completed = data.level10Completed;
        frameTarget = data.frameTarget;
        Application.targetFrameRate = frameTarget;

    }

    public void deleteData()
    {
        level1Completed = false;
        level2Completed = false;
        level3Completed = false;
        level4Completed = false;
        level5Completed = false;
        level6Completed = false;
        level7Completed = false;
        level8Completed = false;
        level9Completed = false;
        level10Completed = false;

        saveData(); //Ensures the data is deleted permenantly 
    }

    public void lowFramesSetting()
    {
        frameTarget = 30;
        saveData();
    }


    public void highFramesSetting()
    {
        frameTarget = 60;
        saveData();
    }
}
