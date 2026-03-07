using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class VideoAssets : MonoBehaviour
{

    //[SerializeField] public SpriteAtlas test;


    public Dictionary<string, Sprite[]> SpriteDictionary;
    
    // public Sprite hair;
    // public Sprite face;
    // public Sprite eyes;
    // public Sprite mouth;
    // public Sprite mainObject;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpriteDictionary = new Dictionary<string, Sprite[]>();
        SpriteDictionary.Add("heads", Resources.LoadAll<Sprite>("VideoAssets/Heads"));
        SpriteDictionary.Add("mouths", Resources.LoadAll<Sprite>("VideoAssets/Mouths"));
        SpriteDictionary.Add("hair", Resources.LoadAll<Sprite>("VideoAssets/Hair"));
        SpriteDictionary.Add("eyes", Resources.LoadAll<Sprite>("VideoAssets/Eyes"));
        // SpriteDictionary.Add("background", Resources.LoadAll<Sprite>("VideoAssets/affinity2"));

    }

    Sprite[] SpriteAtlasFill(SpriteAtlas spriteAtlas)
    {
        Sprite[] newSprite = new Sprite[spriteAtlas.spriteCount];
        spriteAtlas.GetSprites(newSprite);
        return newSprite;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
