
using UnityEngine;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private BattleManager battle;

    private GUIStyle titleStyle;
    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;
    private GUIStyle centerStyle;

    private Texture2D whiteTexture;

    private void Awake()
    {
        whiteTexture = new Texture2D(1, 1);
        whiteTexture.SetPixel(0, 0, Color.white);
        whiteTexture.Apply();
    }

    private void InitializeStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 26;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.white;

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 18;
        labelStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 18;
        buttonStyle.wordWrap = true;

        centerStyle = new GUIStyle(titleStyle);
        centerStyle.alignment = TextAnchor.MiddleCenter;
    }

    private void OnGUI()
    {
        if (battle == null ||
            battle.Player1 == null ||
            battle.Player2 == null)
            return;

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

        DrawFighter(
            battle.Player1,
            25,
            25,
            new Color(0.2f, 0.5f, 1f));

        DrawFighter(
            battle.Player2,
            905,
            25,
            new Color(1f, 0.25f, 0.35f));

        GUI.Label(
            new Rect(440, 15, 400, 40),
            $"ROUND {battle.Round}",
            centerStyle);

        DrawPanel(
            new Rect(240, 390, 800, 50),
            new Color(0.04f, 0.05f, 0.09f, 0.9f));

        string turnText = battle.State switch
        {
            BattleState.Player1Turn =>
                "PLAYER 1'S TURN",

            BattleState.Player2Turn =>
                "PLAYER 2'S TURN",

            BattleState.ResolvingMove =>
                "RESOLVING MOVE...",

            BattleState.GameOver =>
                "BATTLE COMPLETE",

            _ => "STARTING BATTLE"
        };

        GUI.Label(
            new Rect(240, 390, 800, 50),
            turnText,
            centerStyle);

        DrawPanel(
            new Rect(0, 455, 1280, 265),
            new Color(0.04f, 0.05f, 0.09f, 0.97f));

        GUI.Label(
            new Rect(25, 465, 1230, 40),
            battle.BattleMessage ?? "",
            labelStyle);

        if (battle.State == BattleState.GameOver)
        {
            if (GUI.Button(
                new Rect(230, 550, 400, 70),
                "PLAY AGAIN",
                buttonStyle))
            {
                battle.RestartBattle();
            }

            if (GUI.Button(
                new Rect(650, 550, 400, 70),
                "MAIN MENU",
                buttonStyle))
            {
                battle.ReturnToMainMenu();
            }
        }
        else
        {
            DrawMoveButtons();
        }

        GUI.matrix = previousMatrix;
    }

    private void DrawFighter(
        Fighter fighter,
        float x,
        float y,
        Color accent)
    {
        DrawPanel(
            new Rect(x, y, 350, 165),
            new Color(0.04f, 0.05f, 0.09f, 0.92f));

        DrawPanel(
            new Rect(x, y, 350, 4),
            accent);

        GUI.Label(
            new Rect(x + 15, y + 10, 320, 35),
            fighter.FighterName,
            titleStyle);

        GUI.Label(
            new Rect(x + 15, y + 48, 320, 25),
            $"HP: {fighter.Health}/{fighter.MaxHealth}",
            labelStyle);

        DrawBar(
            new Rect(x + 15, y + 76, 320, 13),
            (float)fighter.Health / fighter.MaxHealth,
            new Color(0.2f, 0.85f, 0.4f));

        GUI.Label(
            new Rect(x + 15, y + 92, 320, 25),
            $"EP: {fighter.Energy}/{fighter.MaxEnergy}",
            labelStyle);

        DrawBar(
            new Rect(x + 15, y + 120, 320, 10),
            (float)fighter.Energy / fighter.MaxEnergy,
            accent);

        string guardText =
            fighter.IsGuarding ? " | GUARD ACTIVE" : "";

        GUI.Label(
            new Rect(x + 15, y + 134, 330, 25),
            $"Momentum: {fighter.Momentum}/"
            + $"{fighter.MaxMomentum}{guardText}",
            labelStyle);
    }

    private void DrawMoveButtons()
    {
        for (int i = 0; i < battle.Moves.Count; i++)
        {
            BattleMove move = battle.Moves[i];

            int column = i % 4;
            int row = i / 4;

            float x = 25 + column * 310;
            float y = 515 + row * 85;

            GUI.enabled = battle.CanSelectMove(i);

            string text =
                $"{move.MoveName} ({move.EnergyCost} EP)\n"
                + move.Description;

            if (GUI.Button(
                new Rect(x, y, 300, 75),
                text,
                buttonStyle))
            {
                battle.SelectMove(i);
            }
        }

        GUI.enabled = true;
    }

    private void DrawBar(
        Rect rect,
        float percentage,
        Color color)
    {
        DrawPanel(rect, new Color(0.2f, 0.23f, 0.28f));

        Rect fill = rect;
        fill.width *= Mathf.Clamp01(percentage);

        DrawPanel(fill, color);
    }

    private void DrawPanel(Rect rect, Color color)
    {
        Color previousColor = GUI.color;

        GUI.color = color;
        GUI.DrawTexture(rect, whiteTexture);
        GUI.color = previousColor;
    }

    private void OnDestroy()
    {
        if (whiteTexture != null)
            Destroy(whiteTexture);
    }
}