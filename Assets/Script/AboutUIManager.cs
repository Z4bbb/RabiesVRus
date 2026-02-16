using UnityEngine;

public class AboutNavigation : MonoBehaviour
{
    public GameObject menuPanel;   // Reference to the main menu panel
    public GameObject aboutPanel;  // Reference to the About panel

    // Call this when About button is clicked
    public void ShowAboutPanel()
    {
        menuPanel.SetActive(false);   // Hide the menu
        aboutPanel.SetActive(true);   // Show the About panel
    }

    // Call this when Back button in About panel is clicked
    public void BackToMenu()
    {
        aboutPanel.SetActive(false);  // Hide About panel
        menuPanel.SetActive(true);    // Show menu panel again
    }
}
