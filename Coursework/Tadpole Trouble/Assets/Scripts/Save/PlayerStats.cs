using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;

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
    public int levelsCompleted;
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


    public async void SetupAndSignIn()
    {
        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }


    public async void cloudSave()
    {
        if (level10Completed)
        {
            levelsCompleted = 10;
        }
        else if (level9Completed)
        {
            levelsCompleted = 9;
        }
        else if (level8Completed)
        {
            levelsCompleted = 8;
        }
        else if (level7Completed)
        {
            levelsCompleted = 7;
        }
        else if (level6Completed)
        {
            levelsCompleted = 6;
        }
        else if (level5Completed)
        {
            levelsCompleted = 5;
        }
        else if (level4Completed)
        {
            levelsCompleted = 4;
        }
        else if (level3Completed)
        {
            levelsCompleted = 3;
        }
        else if (level2Completed)
        {
            levelsCompleted = 2;
        }
        else if (level1Completed)
        {
            levelsCompleted = 1;
        }
        else
        {
            levelsCompleted = 0;
        }

        var data = new Dictionary<string, object>{
            {"currentLevel", levelsCompleted},
        };
        try
        {
            Debug.Log("Attempting to save data...");
            await CloudSaveService.Instance.Data.ForceSaveAsync(data);
            Debug.Log("Save data success!");
        }
        catch (ServicesInitializationException e)
        {
            // service not initialized
            Debug.LogError(e);
        }
        catch (CloudSaveValidationException e)
        {
            // validation error
            Debug.LogError(e);
        }
        catch (CloudSaveRateLimitedException e)
        {
            // rate limited
            Debug.LogError(e);
        }
        catch (CloudSaveException e)
        {
            Debug.LogError(e);
        }
    }


    public async void cloudLoad()
    {
        var keysToLoad = new HashSet<string> {
            "currentLevel"
        };
        try
        {
            var loadedData = await CloudSaveService.Instance.Data.LoadAsync(keysToLoad);

            if (loadedData.TryGetValue("currentLevel", out var loadedLevel))
            {
                Debug.Log("Loaded completed levels: " + loadedLevel);

                if (int.Parse(loadedLevel) == 0)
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
                }
                else if (int.Parse(loadedLevel) == 1)
                {
                    level1Completed = true;
                    level2Completed = false;
                    level3Completed = false;
                    level4Completed = false;
                    level5Completed = false;
                    level6Completed = false;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 2)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = false;
                    level4Completed = false;
                    level5Completed = false;
                    level6Completed = false;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 3)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = false;
                    level5Completed = false;
                    level6Completed = false;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 4)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = false;
                    level6Completed = false;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 5)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = false;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 6)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = true;
                    level7Completed = false;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 7)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = true;
                    level7Completed = true;
                    level8Completed = false;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 8)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = true;
                    level7Completed = true;
                    level8Completed = true;
                    level9Completed = false;
                    level10Completed = false;
                }
                else if (int.Parse(loadedLevel) == 9)
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = true;
                    level7Completed = true;
                    level8Completed = true;
                    level9Completed = true;
                    level10Completed = false;
                }
                else
                {
                    level1Completed = true;
                    level2Completed = true;
                    level3Completed = true;
                    level4Completed = true;
                    level5Completed = true;
                    level6Completed = true;
                    level7Completed = true;
                    level8Completed = true;
                    level9Completed = true;
                    level10Completed = true;
                }
            }
            else
            {
                Debug.Log("Completed levels not found in cloud save");
            }
        }
        catch (ServicesInitializationException e)
        {
            // service not initialized
            Debug.LogError(e);
        }
        catch (CloudSaveValidationException e)
        {
            // validation error
            Debug.LogError(e);
        }
        catch (CloudSaveRateLimitedException e)
        {
            // rate limited
            Debug.LogError(e);
        }
        catch (CloudSaveException e)
        {
            Debug.LogError(e);
        }
    }


    public async void cloudDelete()
    {
        await CloudSaveService.Instance.Data.ForceDeleteAsync("currentLevel");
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
