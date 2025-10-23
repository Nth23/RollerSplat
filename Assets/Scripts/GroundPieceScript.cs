using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundPieceScript : MonoBehaviour
{
    public bool isColored = false;
    public ParticleSystem paintSplashFX;

    public void ChangeColor(Color color)
    {
        GetComponent<Renderer>().material.color = color;
        isColored = true;

        // ✅ Play paint splash effect
        // if (paintSplashFX != null)
        // {
        //     // Instantiate the splash slightly above the tile
        //     ParticleSystem splash = Instantiate(
        //         paintSplashFX,
        //         transform.position + Vector3.up * 0.1f,
        //         Quaternion.identity
        //     );

        //     // Match color with the floor
        //     var main = splash.main;
        //     main.startColor = color;

        //     // Play and destroy after 1 sec
        //     splash.Play();
        //     Destroy(splash.gameObject, 1f);
        // }

        GameManger.singleton.CheckComplete();
        FindObjectOfType<GameManger>().CheckComplete();
        
        
    }
}
