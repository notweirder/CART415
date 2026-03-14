using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class MeterStats : MonoBehaviour
{

    public int indexPosition;
    
    public Image myImage;

    public TextMeshProUGUI myText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    
   public void UpdateVal()
   {
       float percent = (float) ProgressStats.hobbyList[indexPosition].hobbyValue / 100;
       myImage.color = ProgressStats.hobbyList[indexPosition].hobbyColor;
       myImage.fillAmount = percent;
       myText.text = ProgressStats.hobbyList[indexPosition].hobbyName.ToUpper();
   }
}
