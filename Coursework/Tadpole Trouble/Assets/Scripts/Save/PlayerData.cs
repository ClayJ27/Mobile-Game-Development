using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PlayerData
{
    public bool level1Completed = false;
    public bool level2Completed = false;
    public bool level3Completed = false;
    public bool level4Completed = false;
    public bool level5Completed = false;
    public bool level6Completed = false;
    public bool level7Completed = false;
    public bool level8Completed = false;
    public bool level9Completed = false;
    public bool level10Completed = false;
    public int frameTarget = 30;

    public PlayerData(PlayerStats player)
    {
        level1Completed = player.level1Completed;
        level2Completed = player.level2Completed;
        level3Completed = player.level3Completed;
        level4Completed = player.level4Completed;
        level5Completed = player.level5Completed;
        level6Completed = player.level6Completed;
        level7Completed = player.level7Completed;
        level8Completed = player.level8Completed;
        level9Completed = player.level9Completed;
        level10Completed = player.level10Completed;
        frameTarget = player.frameTarget;
    }
}
