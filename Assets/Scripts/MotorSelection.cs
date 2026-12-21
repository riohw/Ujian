using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MotorSelection : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private Text selectedText;

    private int selectedMotorIndex = 1;

    private void Start()
    {
        selectedMotorIndex = PlayerPrefs.GetInt("SelectedMotor", 1);
        UpdateSelectedText();
    }

    public void SelectMotor1()
    {
        SelectMotor(1);
    }

    public void SelectMotor2()
    {
        SelectMotor(2);
    }

    public void SelectMotor(int index)
    {
        selectedMotorIndex = index;
        PlayerPrefs.SetInt("SelectedMotor", selectedMotorIndex);
        PlayerPrefs.Save();
        UpdateSelectedText();
    }

    public void PlayGame()
    {
        PlayerPrefs.SetInt("SelectedMotor", selectedMotorIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void UpdateSelectedText()
    {
        if (selectedText != null)
        {
            selectedText.text = "Motor dipilih: Motor Drag " + selectedMotorIndex;
        }
    }
}
