using System.Globalization;
using System.Text;

namespace SozuTap;

public partial class Form1 : Form
{
    private const int MaxLives = 3;

    private static readonly CultureInfo Az = new CultureInfo("az-Latn-AZ");

    // Sözlər siyahısı
    private readonly string[] words =
    {
        "kitab", "kompüter", "proqram", "klaviatura", "monitor",
        "məktəb", "tələbə", "universitet", "internet", "dəftər",
        "qələm", "alma", "çiçək", "dəniz", "günəş"
    };

    private readonly Random random = new Random();

    private string secretWord = "";
    private HashSet<char> guessedLetters = new HashSet<char>();
    private int lives;

    public Form1()
    {
        InitializeComponent();
        StartNewGame();
    }

    // Yeni oyunu başladır: söz seçir, canları bərpa edir
    private void StartNewGame()
    {
        secretWord = words[random.Next(words.Length)].ToLower(Az);
        guessedLetters.Clear();
        lives = MaxLives;

        UpdateWordLabel();
        UpdateLivesLabel();

        txtLetter.Clear();
        txtLetter.Focus();
    }

    // Hərflər açılır, qalanları _ ilə gizlənir (aralarında boşluq)
    private void UpdateWordLabel()
    {
        var sb = new StringBuilder();
        foreach (char c in secretWord)
        {
            sb.Append(guessedLetters.Contains(c) ? c : '_');
            sb.Append(' ');
        }
        lblWord.Text = sb.ToString().TrimEnd();
    }

    private void UpdateLivesLabel()
    {
        lblLives.Text = "Qalan can: " + lives;
    }

    private bool IsWordGuessed()
    {
        return secretWord.All(c => guessedLetters.Contains(c));
    }

    private void btnCheck_Click(object? sender, EventArgs e)
    {
        string input = txtLetter.Text.Trim();

        if (input.Length != 1 || !char.IsLetter(input[0]))
        {
            MessageBox.Show("Zəhmət olmasa, bir hərf daxil edin.", "Xəbərdarlıq",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLetter.Clear();
            txtLetter.Focus();
            return;
        }

        char letter = input.ToLower(Az)[0];

        if (guessedLetters.Contains(letter))
        {
            MessageBox.Show("Bu hərfi artıq yazmısınız.", "Məlumat",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtLetter.Clear();
            txtLetter.Focus();
            return;
        }

        guessedLetters.Add(letter);

        if (secretWord.Contains(letter))
        {
            // Hərf sözdə var - açılır
            UpdateWordLabel();
        }
        else
        {
            // Hərf yoxdur - 1 can azalır
            lives--;
            UpdateLivesLabel();
        }

        txtLetter.Clear();
        txtLetter.Focus();

        if (IsWordGuessed())
        {
            MessageBox.Show("Təbriklər, qazandınız! Söz: " + secretWord, "Qələbə",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            StartNewGame();
        }
        else if (lives <= 0)
        {
            MessageBox.Show("Uduzdunuz! Düzgün söz: " + secretWord, "Məğlubiyyət",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            StartNewGame();
        }
    }
}
