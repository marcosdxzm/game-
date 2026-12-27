using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class WorldStreamer : IDisposable
{
    private readonly List<WorldChunkDefinition> chunks = new List<WorldChunkDefinition>();
    private readonly HashSet<string> loadingScenes = new HashSet<string>(StringComparer.Ordinal);

    public WorldStreamer()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    public void RegisterChunk(WorldChunkDefinition chunk)
    {
        if (chunk != null && !string.IsNullOrWhiteSpace(chunk.sceneName) && !chunks.Contains(chunk))
        {
            chunks.Add(chunk);
        }
    }

    public void Tick(Vector3 playerPosition)
    {
        foreach (WorldChunkDefinition chunk in chunks)
        {
            float distance = Vector3.Distance(playerPosition, chunk.center);
            Scene scene = SceneManager.GetSceneByName(chunk.sceneName);
            bool isLoaded = scene.IsValid() && scene.isLoaded;

            if (distance <= chunk.loadDistance && !isLoaded && !loadingScenes.Contains(chunk.sceneName))
            {
                loadingScenes.Add(chunk.sceneName);
                SceneManager.LoadSceneAsync(chunk.sceneName, LoadSceneMode.Additive);
            }
            else if (distance >= chunk.unloadDistance && isLoaded)
            {
                SceneManager.UnloadSceneAsync(chunk.sceneName);
            }
        }
    }

    public void Dispose()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        chunks.Clear();
        loadingScenes.Clear();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        loadingScenes.Remove(scene.name);
    }

    private void OnSceneUnloaded(Scene scene)
    {
        loadingScenes.Remove(scene.name);
    }
}
