
/*
 * Handle loading and transitioning between scenes.
 * Supports scene names, build indices, and level metadata.
 */

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum LoadSceneBy
{
    LevelStatesManagerArrayOrder = 0,
    BuildSettingsOrder = 1
}

public class SceneTransitionManager : MonoBehaviour
{
    [Header("Scene Transition Settings")]
    public int waitDuration = 1;

    public static SceneTransitionManager singleton;

    [Header("Level Metadata")]
    public LevelMetadataScriptableObject[] levelMetadataScriptables;

    private bool isTransitioning = false;

    private void Awake()
    {
        if (singleton != null && singleton != this)
        {
            Destroy(gameObject);
            return;
        }

        singleton = this;
    }

    private void Start()
    {
        RefreshLevelMetadata();
    }

    private bool RefreshLevelMetadata()
    {
        LevelStatesManager levelStatesManager =
            FindAnyObjectByType<LevelStatesManager>();

        if (levelStatesManager != null &&
            levelStatesManager.levelMetadataScriptables != null &&
            levelStatesManager.levelMetadataScriptables.Length > 0)
        {
            levelMetadataScriptables =
                levelStatesManager.levelMetadataScriptables;
        }

        return levelMetadataScriptables != null &&
               levelMetadataScriptables.Length > 0;
    }

    private bool TryGetSceneName(
        int sceneIndex,
        LoadSceneBy loadOption,
        out string sceneName)
    {
        sceneName = null;

        if (loadOption == LoadSceneBy.BuildSettingsOrder)
        {
            if (sceneIndex < 0 ||
                sceneIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError(
                    "SceneTransitionManager: Invalid build scene index: " +
                    sceneIndex,
                    this
                );
                return false;
            }

            sceneName = System.IO.Path.GetFileNameWithoutExtension(
                SceneUtility.GetScenePathByBuildIndex(sceneIndex)
            );

            return true;
        }

        if (!RefreshLevelMetadata())
        {
            Debug.LogError(
                "SceneTransitionManager: No level metadata configured.",
                this
            );
            return false;
        }

        if (sceneIndex < 0 ||
            sceneIndex >= levelMetadataScriptables.Length)
        {
            Debug.LogError(
                "SceneTransitionManager: Invalid metadata index: " +
                sceneIndex,
                this
            );
            return false;
        }

        LevelMetadataScriptableObject metadata =
            levelMetadataScriptables[sceneIndex];

        if (metadata == null ||
            string.IsNullOrEmpty(metadata.levelName))
        {
            Debug.LogError(
                "SceneTransitionManager: Missing level metadata " +
                "or scene name at index " + sceneIndex,
                this
            );
            return false;
        }

        sceneName = metadata.levelName;
        return true;
    }

    private bool SceneIsAvailable(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError(
                "SceneTransitionManager: Scene name is empty.",
                this
            );
            return false;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "SceneTransitionManager: Scene '" + sceneName +
                "' is not included in the build. " +
                "Check File > Build Profiles > Scene List.",
                this
            );
            return false;
        }

        return true;
    }

    // --------------------------------------------------
    // Load scene by index
    // --------------------------------------------------

    public void GoToScene(
        int sceneIndex,
        LoadSceneBy loadOption =
            LoadSceneBy.LevelStatesManagerArrayOrder)
    {
        if (TryGetSceneName(
            sceneIndex,
            loadOption,
            out string sceneName))
        {
            GoToScene(sceneName);
        }
    }

    // --------------------------------------------------
    // Load scene by name
    // --------------------------------------------------

    public void GoToScene(string sceneName)
    {
        if (isTransitioning || !SceneIsAvailable(sceneName))
        {
            return;
        }

        StartCoroutine(GoToSceneRoutine(sceneName));
    }

    private IEnumerator GoToSceneRoutine(string sceneName)
    {
        isTransitioning = true;

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0, waitDuration)
        );

        Debug.Log(
            "SceneTransitionManager: Loading " + sceneName
        );

        SceneManager.LoadScene(sceneName);
    }

    // --------------------------------------------------
    // Load scene asynchronously by index
    // --------------------------------------------------

    public void GoToSceneAsync(
        int sceneIndex,
        LoadSceneBy loadOption =
            LoadSceneBy.LevelStatesManagerArrayOrder)
    {
        if (TryGetSceneName(
            sceneIndex,
            loadOption,
            out string sceneName))
        {
            GoToSceneAsync(sceneName);
        }
    }

    // --------------------------------------------------
    // Load scene asynchronously by name
    // --------------------------------------------------

    public void GoToSceneAsync(string sceneName)
    {
        if (isTransitioning || !SceneIsAvailable(sceneName))
        {
            return;
        }

        StartCoroutine(GoToSceneAsyncRoutine(sceneName));
    }

    private IEnumerator GoToSceneAsyncRoutine(string sceneName)
    {
        isTransitioning = true;

        Debug.Log(
            "SceneTransitionManager: Loading asynchronously: " +
            sceneName
        );

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName);

        if (operation == null)
        {
            isTransitioning = false;
            Debug.LogError(
                "SceneTransitionManager: Could not load " +
                sceneName,
                this
            );
            yield break;
        }

        operation.allowSceneActivation = false;

        float elapsed = 0f;
        float delay = Mathf.Max(0, waitDuration);

        while (elapsed < delay || operation.progress < 0.9f)
        {
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        operation.allowSceneActivation = true;

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    // --------------------------------------------------
    // NEXT LEVEL - AUTOMATIC SCENE NAME DETECTION
    // --------------------------------------------------

    public void LoadNextLevel()
    {
        string currentSceneName =
            SceneManager.GetActiveScene().name;

        if (!currentSceneName.StartsWith("Level") ||
            !int.TryParse(
                currentSceneName.Substring(5),
                out int currentLevelNumber))
        {
            Debug.LogError(
                "SceneTransitionManager: Cannot determine " +
                "the next level from scene '" +
                currentSceneName + "'.",
                this
            );
            return;
        }

        string nextSceneName =
            "Level" + (currentLevelNumber + 1);

        if (!SceneIsAvailable(nextSceneName))
        {
            Debug.LogWarning(
                "SceneTransitionManager: No next level " +
                "available after " + currentSceneName,
                this
            );
            return;
        }

        Debug.Log(
            "SceneTransitionManager: Next level is " +
            nextSceneName
        );

        GoToScene(nextSceneName);
    }

    // --------------------------------------------------
    // Cleanup
    // --------------------------------------------------

    private void OnDestroy()
    {
        if (singleton == this)
        {
            singleton = null;
        }
    }
}
