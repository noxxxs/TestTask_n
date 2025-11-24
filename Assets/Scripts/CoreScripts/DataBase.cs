using UnityEngine;
using Firebase.Database;
using System;
using Firebase;

public class DataBase : MonoBehaviour
{
    public static DataBase instance;

    public DataFromFireBase Data { private set; get; } = new DataFromFireBase();
    private DatabaseReference _databaseRef;
    public event Action<int> OnAnswersCountLoaded;
    private bool _isInitialized = false;

    int _allowedTimes = 60;
    int _currentLoadAttemp = 0;
    private void Awake()
    {
        if (instance != null && instance != this) 
        { 
            Destroy(gameObject); 
        } else
        {
            instance = this;
        }
        InitializeFirebase();
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task => {
            var dependencyStatus = task.Result;
            if (task.IsCompletedSuccessfully && dependencyStatus == DependencyStatus.Available)
            {
                _databaseRef = FirebaseDatabase.DefaultInstance.RootReference;
                Debug.Log("Firebase initialized");
                _isInitialized = true;
                _currentLoadAttemp = 0;
                LoadDataFromServer();
            }
            else
            {
                _isInitialized = false;
                Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    public void LoadDataFromServer()
    {
        if (!_isInitialized)
        {
            _currentLoadAttemp++;
            if (_currentLoadAttemp <= _allowedTimes)
            {
                Invoke(nameof(LoadDataFromServer), 1f);
                return;
            }
        }

        FirebaseDatabase.DefaultInstance.GetReference("AnswersCount").GetValueAsync().ContinueWith(task => {
            if (task.IsFaulted)
            {
                Debug.LogError("Failed to read AnswersCount: " + task.Exception);
            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (snapshot.Exists && int.TryParse(snapshot.Value.ToString(), out int val))
                {
                    
                    Data.AnswersCount = val;
                    Debug.Log(val);
                    // Raise event for extra flexability
                    OnAnswersCountLoaded?.Invoke(val);
                }
                else
                {
                    Debug.LogWarning("AnswersCount not found or invalid. Using default.");
                }
            }
        });
    }

}

[System.Serializable]
public class DataFromFireBase
{
    public int AnswersCount;
}