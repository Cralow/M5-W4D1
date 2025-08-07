using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] TerrainSounds[] terrainSounds;
    public static AudioManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;     
    }

    public void RandomTerrainSound(int terrainLayer)
    {
        foreach (var terrainSound in terrainSounds)
        {
            if(terrainSound.LayerIndex == terrainLayer)
            {
                int randomIndex = Random.Range(0, terrainSound.SoundClips.Length);
                string clip = terrainSound.SoundClips[randomIndex];

                if (clip != null)
                {
                    Debug.Log($"è andata in play la clip: {clip}");
                }
                return;
            }



        }

    }

}
