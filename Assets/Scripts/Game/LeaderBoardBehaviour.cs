using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using TMPro;

using System;
using System.Threading.Tasks;
using System.Collections.Generic;

public class LeaderBoardBehaviour : MonoBehaviour
{   
    [Header("References")]
    [SerializeField] private TMP_Text[] leaderboardNames;
    [SerializeField] private float leaderboardHeartbeat = 15f;

    private float startTime;
    public static LeaderBoardBehaviour Instance {get; private set;}

    private void Awake()
    {
        if(Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
    
        Instance = this;
    }
    
    private async void Start()
    {
        startTime = Time.time;

        try
        {
            await UnityServices.InitializeAsync();

            await AuthenticationService.Instance.SignInAnonymouslyAsync();

            string playerName = PlayerPrefs.GetString("player-name", "");

            if (string.IsNullOrEmpty(playerName))
            {
                playerName = "Player_" + UnityEngine.Random.Range(1000000, 9999999);

                PlayerPrefs.SetString("player-name", playerName);
                PlayerPrefs.Save();
            }

            await AuthenticationService.Instance.UpdatePlayerNameAsync(playerName);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private void FixedUpdate()
    {
        if(Time.time - startTime >= leaderboardHeartbeat)
        {
            UpdateLeaderboard();
            startTime = Time.time;
        }
    }

    public async void UpdateLeaderboard()
    {
        int level = GameBehaviour.Instance.getCurrentLevel();
        Dictionary<string, float> players = await GetLeaderboard(level);

        for(int i = 0; i < 6; i++)
        {
            leaderboardNames[i].text = " — ";
        }

        int index = 0;
        foreach (var player in players)
        {
            double playerScore = Math.Truncate(player.Value * 100f) / 100f;
            leaderboardNames[index].text = (index + 1) + ". " + player.Key + " : " + playerScore + "s";
            index++;
        }

        string playerName = PlayerPrefs.GetString("player-name", "");
        float[] selfScore = await SearchPlayer(level, playerName);

        double score = Math.Truncate(selfScore[1] * 100f) / 100f;

        leaderboardNames[6].text = selfScore[0] + ". " + playerName + " : " + score + "s";
    }

    public async void SubmitScore(int level, float score)
    {
        try
        {
            await LeaderboardsService.Instance.AddPlayerScoreAsync("level_" + level, score);
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    public async Task<Dictionary<string, float>> GetLeaderboard(int level)
    {
        Dictionary<string, float> topPlayers = new Dictionary<string, float>();
        
        try
        {
            var scores = await LeaderboardsService.Instance.GetScoresAsync("level_" + level);

            int rank = 1;
            foreach (var entry in scores.Results)
            {
                if(rank == 6) break;

                string displayName = entry.PlayerName;
                if(!string.IsNullOrEmpty(displayName) && displayName.Contains("#"))
                {
                    displayName = displayName.Split("#")[0];
                }

                topPlayers[displayName] = (float)entry.Score;

                rank++;
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        return topPlayers;
    }

    public async Task<float[]> SearchPlayer(int level, string playerName)
    {
    float[] output = new float[2];
        try
        {
            var scores = await LeaderboardsService.Instance.GetScoresAsync("level_" + level);

            int rank = 1;

            foreach (var entry in scores.Results)
            {
                string name = entry.PlayerName ?? "";

                if (name.Contains("#"))
                    name = name.Split('#')[0];

                if (name.Equals(playerName, StringComparison.OrdinalIgnoreCase))
                {
                    output[0] = rank;
                    output[1] = (float)entry.Score;
                    break;
                }

                rank++;
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }

        return output;
    }
}
