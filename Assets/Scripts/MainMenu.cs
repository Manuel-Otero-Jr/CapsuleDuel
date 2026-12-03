
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private enum MenuPage
    {
        Main,
        Options,
        Credits,
        Instructions
    }

    private MenuPage currentPage = MenuPage.Main;

    private float volume = 1f;

    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle buttonStyle;

    private void Start()
    {
        volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = volume;
    }

    private void InitializeStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 56;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 22;
        textStyle.alignment = TextAnchor.MiddleCenter;
        textStyle.wordWrap = true;
        textStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 24;
    }

    private void OnGUI()
    {
        InitializeStyles();

        Matrix4x4 previousMatrix = GUI.matrix;

        float scale = Mathf.Min(
            Screen.width / 1280f,
            Screen.height / 720f);

        float offsetX =
            (Screen.width - 1280f * scale) / 2f;

        float offsetY =
            (Screen.height - 720f * scale) / 2f;

        GUI.matrix = Matrix4x4.TRS(
            new Vector3(offsetX, offsetY, 0),
            Quaternion.identity,
            new Vector3(scale, scale, 1));

        switch (currentPage)
        {
            case MenuPage.Main:
                DrawMainMenu();
                break;

            case MenuPage.Options:
                DrawOptions();
                break;

            case MenuPage.Credits:
                DrawCredits();
                break;

            case MenuPage.Instructions:
                DrawInstructions();
                break;
        }

        GUI.matrix = previousMatrix;
    }

    private void DrawMainMenu()
    {
        DrawTitle("CAPSULE DUEL");

        GUI.Label(
            new Rect(240, 155, 800, 50),
            "A Local Two-Player Strategy RPG",
            textStyle);

        if (DrawButton("PLAY", 240))
            currentPage = MenuPage.Instructions;

        if (DrawButton("OPTIONS", 320))
            currentPage = MenuPage.Options;

        if (DrawButton("CREDITS", 400))
            currentPage = MenuPage.Credits;

        if (DrawButton("QUIT", 480))
            QuitGame();
    }

    private void DrawOptions()
    {
        DrawTitle("OPTIONS");

        GUI.Label(
            new Rect(390, 240, 500, 50),
            $"Master Volume: {Mathf.RoundToInt(volume * 100)}%",
            textStyle);

        float newVolume = GUI.HorizontalSlider(
            new Rect(440, 310, 400, 30),
            volume,
            0f,
            1f);

        if (!Mathf.Approximately(volume, newVolume))
        {
            volume = newVolume;

            AudioListener.volume = volume;

            PlayerPrefs.SetFloat("MasterVolume", volume);
        }

        if (DrawButton("BACK", 480))
        {
            PlayerPrefs.Save();
            currentPage = MenuPage.Main;
        }
    }

    private void DrawCredits()
    {
        DrawTitle("CREDITS");

        GUI.Label(
            new Rect(240, 200, 800, 250),
            "Capsule Duel\n\n"
            + "Intermediate Game Design Project\n\n"
            + "Developed by Manuel Otero\n\n"
            + "Created using Unity and C#",
            textStyle);

        if (DrawButton("BACK", 520))
            currentPage = MenuPage.Main;
    }

    private void DrawInstructions()
    {
        DrawTitle("HOW TO PLAY");

        GUI.Label(
            new Rect(190, 160, 900, 350),

            "Two players share the same computer.\n\n"

            + "Players alternate turns by selecting one move.\n"

            + "Reduce your opponent's HP to zero to win.\n"

            + "Energy is required for stronger abilities.\n"

            + "Regenerate 5 energy at the start of each turn.\n"

            + "Guard reduces the next incoming attack.\n"

            + "Land three damaging attacks to unlock Rift Burst.\n"

            + "After 25 rounds, the fighter with more HP wins.\n"

            + "Equal remaining HP results in a draw.",

            textStyle);

        if (DrawButton("START DUEL", 530))
            SceneManager.LoadScene("BattleArena");

        if (DrawButton("BACK", 610))
            currentPage = MenuPage.Main;
    }

    private void DrawTitle(string title)
    {
        GUI.Label(
            new Rect(140, 65, 1000, 90),
            title,
            titleStyle);
    }

    private bool DrawButton(string text, float y)
    {
        return GUI.Button(
            new Rect(440, y, 400, 65),
            text,
            buttonStyle);
    }

    private void QuitGame()
    {
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}