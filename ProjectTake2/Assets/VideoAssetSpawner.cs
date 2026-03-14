using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class VideoAssetSpawner : MonoBehaviour
{
    //video assets script
    public VideoAssets VideoAssets;

    
    //reference gameObject to maxamize the space of the parent

    //template for the asset image
    public GameObject AssetTemplate;

    private GameObject assetHolder;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnVideoAssets();
    }

    
    
    public void SpawnVideoAssets()
    {
        //creates a video gameObject
        
        //creates an assetHolder within the video gameObject
        assetHolder = CreateAssetHolder("asset holder",this.transform);

        
        //creates each of the sprites, sets their size and position
        SetAssetPositionSize(assetHolder, "heads",new Vector2(0.5f,0.5f),3);
        SetAssetPositionSize(assetHolder,"eyes",new Vector2(0.5f,0.525f),3);
        SetAssetPositionSize(assetHolder,"mouths",new Vector2(0.5f,0.5f),3);
        SetAssetPositionSize(assetHolder,"hair",new Vector2(0.5f,0.5f),3);

        
    }

    //creates a gameObject that is meant to hold assets (includes a rectTransform)
    GameObject CreateAssetHolder(string myName, Transform myParentTransform)
    {
        //sets the name and parent of the gameObject
        GameObject thisAssetHolder = new GameObject();
        thisAssetHolder.transform.SetParent(myParentTransform);
        thisAssetHolder.name = myName;
        
        //sets the size of the gameObject's rectTransform to that of its parent
        RectTransform assetHolderRectTransform = thisAssetHolder.AddComponent<RectTransform>();
        assetHolderRectTransform.localScale = Vector2.one;
        assetHolderRectTransform.SetParent(myParentTransform);
        
        assetHolderRectTransform.anchorMin = Vector2.zero;
        assetHolderRectTransform.anchorMax = Vector2.one;
        
        assetHolderRectTransform.offsetMin = Vector2.zero;
        assetHolderRectTransform.offsetMax = Vector2.zero;

        return thisAssetHolder;
    }

    void SetAssetPositionSize(GameObject parent, string myName, Vector2 myVector2, float scale)
    {
        //gets the rect of the container (the script uses its width and height for positioning elements)
            Rect containerRect = this.transform.GetComponent<RectTransform>().rect;
        
            //instantiates a gameObject for the sprite that will be added into the scene
            GameObject thisSprite = Instantiate(AssetTemplate,parent.transform);
        
            
            //gets the rectTransform of the sprite gameObject
            RectTransform rectTransform = thisSprite.GetComponent<RectTransform>();
            
            //sets the gameObject name to the name in the dictionary
            thisSprite.name = myName;

            //sets the sprite in the sprite gameObject to a random sprite from the corresponding array
            thisSprite.GetComponent<Image>().sprite = VideoAssets.SpriteDictionary[myName][Random.Range(0,VideoAssets.SpriteDictionary.Count)];
            thisSprite.GetComponent<Image>().color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
            
            
            //creates x and y position variables
            Vector2 containerSizeVector = new Vector2(containerRect.width, containerRect.height);
            
            //scale vector2
            myVector2 = containerSizeVector * myVector2;
            
            //applies the new position to the gameObject's recttransform
            rectTransform.anchoredPosition = new Vector3(myVector2.x, -myVector2.y, 0);
            rectTransform.sizeDelta = new Vector2(300, 300);
            // rectTransform.localScale = Vector2.one*3;
            rectTransform.ForceUpdateRectTransforms();
            
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
