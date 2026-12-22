using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UiService : MonoBehaviour
{
    public TextMeshProUGUI meeterPonts_Text;


    public TextMeshProUGUI redDwarfCount_Text;
    public TextMeshProUGUI redDwarfCost_Text;

    public GameObject yellowDwarf_Button;
    public TextMeshProUGUI yellowDwarfCount_Text;
    public TextMeshProUGUI yellowDwarfCost_Text;

    public GameObject blueGiant_Button;
    public TextMeshProUGUI blueGiantCount_Text;
    public TextMeshProUGUI blueGiantCost_Text;

    public GameObject redGiant_Button;
    public TextMeshProUGUI redGiantCount_Text;
    public TextMeshProUGUI redGiantCost_Text;

    public GameObject neutronStar_Button;
    public TextMeshProUGUI neutronStarCount_Text;
    public TextMeshProUGUI neutronStarCost_Text;

    public GameObject blackHole_Button;
    public TextMeshProUGUI blackHoleCount_Text;
    public TextMeshProUGUI blackHoleCost_Text;


    private string meeterPonts;


    void Update()
    {
        if (DataService.Instance.data.meeterPoints_Mantissa < 9)
        {
            int number = (int)(DataService.Instance.data.meeterPoints_Mantissa * Math.Pow(10, DataService.Instance.data.meeterPoints_Exponent));
            meeterPonts = number.ToString("N0");
        }
        else { meeterPonts = DataService.Instance.data.meeterPoints_Mantissa.ToString("F2") + "e" + DataService.Instance.data.meeterPoints_Exponent.ToString(); }

        meeterPonts_Text.SetText(meeterPonts);


        redDwarfCount_Text.SetText(DataService.Instance.data.redDwarfs.ToString());
        if (DataService.Instance.data.redDwarfs >= 10)
        {
            yellowDwarf_Button.SetActive(true);
            yellowDwarfCount_Text.SetText(DataService.Instance.data.yellowDwarfs.ToString());
        }
        else { yellowDwarf_Button.SetActive(false); }
        if (DataService.Instance.data.blueGigants >= 10)
        {
            blueGiant_Button.SetActive(true);
            blueGiantCount_Text.SetText(DataService.Instance.data.blueGigants.ToString());
        }
        else {  blueGiant_Button.SetActive(false); }
        if (DataService.Instance.data.redGigants >= 10)
        {
            redGiant_Button.SetActive(true);
            redGiantCount_Text.SetText(DataService.Instance.data.redGigants.ToString());
        }
        else {  redGiant_Button.SetActive(false); }
        if (DataService.Instance.data.neutronStars >= 10)
        {
            neutronStar_Button.SetActive(true);
            neutronStarCount_Text.SetText(DataService.Instance.data.neutronStars.ToString());
        }
        else { neutronStar_Button.SetActive(false); }
        if (DataService.Instance.data.blackHoles >= 10)
        {
            blackHole_Button.SetActive(true);
            blackHoleCount_Text.SetText(DataService.Instance.data.blackHoles.ToString());
        }
        else {  blackHole_Button.SetActive(false); }
    }
}
