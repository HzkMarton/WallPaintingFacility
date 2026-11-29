using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WallPaintingFacility
{
    /// <summary>
    /// Interaction logic for PlayerScores.xaml
    /// </summary>
    public partial class PlayerScores : UserControl
    {
        private static readonly HttpClient client = new HttpClient();

        private List<Score> Scores = new List<Score>();

        public PlayerScores()
        {
            InitializeComponent();
            LevelSelect.Items.Add("All");
            LevelSelect.SelectedItem = "All";
            Loaded += PlayerScores_Loaded;
        }

        private async void PlayerScores_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadScores();
        }

        private async Task LoadScores()
        {
            try
            {
                Scores = await client.GetFromJsonAsync<List<Score>>(
                    "https://localhost:7091/api/score"
                ) ?? new List<Score>();

                foreach (var item in Scores)
                {
                    StatDisplay.Items.Add(
                        $"{item.Id} | {item.PlayerName} | {item.Level} | {item.Steps} | {item.Time}"
                    );
                    if (!LevelSelect.Items.Contains(item.Level))
                    {
                        LevelSelect.Items.Add(item.Level);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PlayerSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            StatDisplay.Items.Clear();
            foreach (var item in Scores)
            {
                bool levelMatches = LevelSelect.SelectedItem.ToString() == "All"
                                    || Convert.ToString(item.Level) == LevelSelect.SelectedItem.ToString();
                bool nameMatches = PlayerSearch.Text == "Player search"
                                   || item.PlayerName.IndexOf(
                                       PlayerSearch.Text,
                                       StringComparison.OrdinalIgnoreCase) >= 0;

                if (levelMatches && nameMatches)
                {
                    StatDisplay.Items.Add(
                        $"{item.Id} | {item.PlayerName} | {item.Level} | {item.Steps} | {item.Time}"
                    );
                }
            }
        }

        private void PlayerSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (PlayerSearch.Text == "Player search")
            {
                PlayerSearch.Text = string.Empty;
            }
        }

        private void PlayerSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (PlayerSearch.Text == string.Empty)
            {
                PlayerSearch.Text = "Player search";
                foreach (var item in Scores)
                {
                    bool levelMatches = LevelSelect.SelectedItem.ToString() == "All"
                                    || Convert.ToString(item.Level) == LevelSelect.SelectedItem.ToString();
                    if (levelMatches)
                    {
                        StatDisplay.Items.Add(
                            $"{item.Id} | {item.PlayerName} | {item.Level} | {item.Steps} | {item.Time}"
                        );
                    }
                }
            }
        }

        private void LevelSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StatDisplay.Items.Clear();
            foreach (var item in Scores)
            {
                bool levelMatches = LevelSelect.SelectedItem.ToString() == "All"
                                    || Convert.ToString(item.Level) == LevelSelect.SelectedItem.ToString();
                bool nameMatches = PlayerSearch.Text == "Player search"
                                   || item.PlayerName.IndexOf(
                                       PlayerSearch.Text,
                                       StringComparison.OrdinalIgnoreCase) >= 0;

                if (levelMatches && nameMatches)
                {
                    StatDisplay.Items.Add(
                        $"{item.Id} | {item.PlayerName} | {item.Level} | {item.Steps} | {item.Time}"
                    );
                }
            }
        }
    }
}
public class Score
{
    public int Id { get; set; }
    public string PlayerName { get; set; }
    public int Level { get; set; }
    public int Steps { get; set; }
    public int Time { get; set; }
}