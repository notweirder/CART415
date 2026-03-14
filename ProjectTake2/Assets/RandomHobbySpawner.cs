using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

public class RandomHobbySpawner : MonoBehaviour
{
    public GameObject hobbyButtonTemplate;

    public Button myButton;
    
    public VideoSpawner VideoSpawner;


    private int numActiveHobbies;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        numActiveHobbies = 0;
        //add the function AddNewHobbyWithVideo to the button's onClick listener
        myButton.onClick.AddListener(AddNewHobbyWithVideo);
    }
    
    void AddNewHobbyWithVideo()
    {
        //look through each of the hobbies in the list
        for (int i = 0; i < ProgressStats.hobbyList.Count; i++)
        {
            //if the hobby has not been activated yet
            if (ProgressStats.hobbyList[i].isActive == false)
            {
                numActiveHobbies++;
                string thisName = ProgressStats.hobbyList[i].hobbyName;
                //activate the hobby, instantiate a new button for the hobby, and spawn a video for the hobby
                GameObject newHobbyButton = Instantiate(hobbyButtonTemplate, this.transform.parent);
                
                //sets the button category
                newHobbyButton.GetComponent<ButtonScript>().buttonCategory = thisName;
                newHobbyButton.GetComponent<Image>().color = ProgressStats.hobbyList[i].hobbyColor;
                VideoSpawner.SpawnVideo(Random.Range(0,11),thisName);

                //if all hobbies are spawned, destroy the random hobby spawner
                if (numActiveHobbies == ProgressStats.hobbyList.Count)
                {
                    Destroy(gameObject);
                }
                break;
            }
        }
        
    }
}
