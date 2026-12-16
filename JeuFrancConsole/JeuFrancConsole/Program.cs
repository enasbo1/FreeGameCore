using System.Diagnostics;
using System.Numerics;
using System.Text;
using JeuFrancCore;

/// <summary>
/// Pong console, joueur contre joueur (2 joueurs sur le même clavier).
///   Joueur 1 (gauche) : Espace  -> inverse la direction de sa barre
///   Joueur 2 (droite) : Entrée  -> inverse la direction de sa barre
///   P : pause    Échap : quitter
/// La logique du jeu est entièrement dans JeuFrancCore ; ce programme ne fait que lire le clavier et afficher.
/// </summary>
internal static class Program
{
    private const int Width = 72;       // colonnes du terrain
    private const int Height = 20;      // lignes du terrain
    private const int ScoreToWin = 5;   // points pour gagner un match
    private const int FrameMs = 30;     // ~30 images par seconde

    // Terrain 2:1 pour compenser le fait qu'un caractère est ~2x plus haut que large.
    private static readonly InitParams GameParams = new()
    {
        FieldSize = new Vector2(20f, 10f),
        BallSpeed = 2.2f,
        PlayerSpeed = 1.8f,
        PlayerRatio = 0.2f
    };

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            Console.CursorVisible = false;
            ShowTitle();

            bool replay;
            do
            {
                replay = PlayMatch();
            } while (replay);
        }
        finally
        {
            Console.CursorVisible = true;
            Console.ResetColor();
            Console.Clear();
        }
    }

    // ------------------------------------------------------------------ écrans

    private static void ShowTitle()
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("   ╔═══════════════════════════════╗");
        Console.WriteLine("   ║      P O N G   2 joueurs      ║");
        Console.WriteLine("   ╚═══════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("   Chaque barre avance en continu.");
        Console.WriteLine("   Appuie sur ta touche pour changer sa direction !");
        Console.WriteLine();
        Console.WriteLine("     Joueur 1 (gauche) : ESPACE");
        Console.WriteLine("     Joueur 2 (droite) : ENTRÉE");
        Console.WriteLine("     P : pause     Échap : quitter");
        Console.WriteLine();
        Console.WriteLine($"   La balle sort de ton côté : tu perds le point. Premier à {ScoreToWin} points gagne.");
        Console.WriteLine();

        try
        {
            if (Console.WindowWidth < Width + 2 || Console.WindowHeight < Height + 7)
                Console.WriteLine($"   /!\\ Agrandis la fenêtre : il faut au moins {Width + 2}x{Height + 7} caractères.");
        }
        catch (IOException) { /* taille de fenêtre indisponible */ }

        Console.WriteLine("   Appuie sur une touche pour commencer...");
        Console.ReadKey(true);
        Console.Clear();
    }

    // ------------------------------------------------------------------ partie

    /// <returns>true pour rejouer, false pour quitter.</returns>
    private static bool PlayMatch()
    {
        Game game = new ();
        game.Init(2, GameParams);
        
        (Vector2, Vector2, Vector2) state = game.GetState();

        int score1 = 0, score2 = 0;
        bool paused = false;
        string message = "";

        Console.Clear();
        FlushKeys();

        var clock = Stopwatch.StartNew();
        double last = clock.Elapsed.TotalSeconds;

        while (true)
        {
            // --- entrées : chaque appui = un "changement de direction" pour le joueur concerné
            bool toggle1 = false, toggle2 = false;
            while (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.Spacebar: toggle1 = true; break;
                    case ConsoleKey.Enter: toggle2 = true; break;
                    case ConsoleKey.P: paused = !paused; break;
                    case ConsoleKey.Escape: return false;
                }
            }

            double now = clock.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(now - last, 0.05); // évite les gros sauts si la fenêtre a gelé
            last = now;

            if (!paused)
            {
                state = game.Step(dt, (toggle1, toggle2));
                
            }

            Draw(state, game.GetDirection(), score1, score2, paused ? "PAUSE (P pour reprendre)" : message);
            Thread.Sleep(FrameMs);
        }
    }

    private static bool AskReplay()
    {
        FlushKeys();
        while (true)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Enter) return true;
            if (key == ConsoleKey.Escape) return false;
        }
    }

    private static void FlushKeys()
    {
        while (Console.KeyAvailable)
            Console.ReadKey(true);
    }

    // ------------------------------------------------------------------ affichage

    private static void Draw((Vector2 ball, Vector2 p1, Vector2 p2) state, (bool, bool) directions,
        int score1, int score2, string message)
    {
        float fx = GameParams.FieldSize.X;
        float fy = GameParams.FieldSize.Y;
        float halfBar = GameParams.PlayerRatio * fy;

        // terrain : ' ' vide, ':' filet central, '#' barre, 'O' balle
        var grid = new char[Height, Width];
        for (int r = 0; r < Height; r++)
            for (int c = 0; c < Width; c++)
                grid[r, c] = (c == Width / 2 && r % 2 == 0) ? ':' : ' ';

        DrawBar(grid, state.p1, halfBar, fx, fy);
        DrawBar(grid, state.p2, halfBar, fx, fy);

        int bc = Math.Clamp(ToCol(state.ball.X, fx), 0, Width - 1);
        int br = Math.Clamp(ToRow(state.ball.Y, fy), 0, Height - 1);
        grid[br, bc] = 'O';

        // en-tête : scores + direction courante de chaque barre
        int total = Width + 2;
        string left = $" J1 {Arrow(directions.Item1)}  {score1}";
        string right = $"{score2}  {Arrow(directions.Item2)} J2 ";
        const string mid = "PONG";
        int free = Math.Max(2, total - left.Length - right.Length - mid.Length);
        string header = left + new string(' ', free / 2) + mid + new string(' ', free - free / 2) + right;

        var sb = new StringBuilder();
        sb.AppendLine(header);
        sb.Append('╔').Append('═', Width).AppendLine("╗");
        for (int r = 0; r < Height; r++)
        {
            sb.Append('║');
            for (int c = 0; c < Width; c++)
                sb.Append(grid[r, c] == '#' ? '█' : grid[r, c]);
            sb.AppendLine("║");
        }
        sb.Append('╚').Append('═', Width).AppendLine("╝");
        sb.AppendLine(" J1 : Espace    J2 : Entrée    P : pause    Échap : quitter".PadRight(total));
        sb.AppendLine((" " + message).PadRight(total));

        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }

    private static void DrawBar(char[,] grid, Vector2 bar, float halfBar, float fx, float fy)
    {
        int col = Math.Clamp(ToCol(bar.X, fx), 0, Width - 1);
        int top = Math.Clamp(ToRow(bar.Y + halfBar, fy), 0, Height - 1);
        int bottom = Math.Clamp(ToRow(bar.Y - halfBar, fy), 0, Height - 1);
        for (int r = top; r <= bottom; r++)
            grid[r, col] = '#';
    }

    private static int ToCol(float x, float fx) => (int)MathF.Round((x + fx) / (2f * fx) * (Width - 1));

    // Y+ = vers le haut de l'écran
    private static int ToRow(float y, float fy) => (int)MathF.Round((fy - y) / (2f * fy) * (Height - 1));

    private static char Arrow(bool up) => up ? '▲' : '▼';
}
