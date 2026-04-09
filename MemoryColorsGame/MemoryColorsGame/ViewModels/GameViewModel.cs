using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MemoryColorsGame.Models;

namespace MemoryColorsGame.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ColorItem> Colors { get; set; }

        private int score;
        public int Score
        {
            get => score;
            set
            {
                score = value;
                OnPropertyChanged();
            }
        }

        private int level;
        public int Level
        {
            get => level;
            set
            {
                level = value;
                OnPropertyChanged();
            }
        }

        private string message;
        public string Message
        {
            get => message;
            set
            {
                message = value;
                OnPropertyChanged();
            }
        }

        private string instructionMessage;
        public string InstructionMessage
        {
            get => instructionMessage;
            set
            {
                instructionMessage = value;
                OnPropertyChanged();
            }
        }

        private List<string> gameSequence;
        private List<string> playerSequence;
        private Random random;

        public ICommand ColorTapCommand { get; }
        public ICommand StartGameCommand { get; }

        public GameViewModel()
        {
            Colors = new ObservableCollection<ColorItem>
            {
                new ColorItem { Name = "Rouge", Color = "Red" },
                new ColorItem { Name = "Bleu", Color = "Blue" },
                new ColorItem { Name = "Vert", Color = "Green" },
                new ColorItem { Name = "Jaune", Color = "Yellow" }
            };

            gameSequence = new List<string>();
            playerSequence = new List<string>();
            random = new Random();

            Score = 0;
            Level = 1;
            Message = "Appuyez sur Démarrer";
            InstructionMessage = "";

            ColorTapCommand = new Command<ColorItem>(OnColorTapped);
            StartGameCommand = new Command(StartGame);
        }

        private async void StartGame()
        {
            Score = 0;
            Level = 1;
            gameSequence.Clear();
            playerSequence.Clear();
            InstructionMessage = "";

            await NextRound();
        }

        private async Task NextRound()
        {
            Message = "Regardez la séquence...";
            InstructionMessage = "";
            playerSequence.Clear();

            var randomColor = Colors[random.Next(Colors.Count)].Name;
            gameSequence.Add(randomColor);

            await ShowSequence();

            Message = "À votre tour";
            InstructionMessage = $"Cliquez sur {gameSequence.Count} couleur(s).";
        }

        private async Task ShowSequence()
        {
            string sequenceText = "";

            foreach (var color in gameSequence)
            {
                sequenceText += color + " ";
                Message = "Séquence : " + sequenceText.Trim();
                await Task.Delay(800);
            }

            await Task.Delay(500);
        }

        private async void OnColorTapped(ColorItem colorItem)
        {
            if (Message != "À votre tour")
                return;

            playerSequence.Add(colorItem.Name);

            int currentIndex = playerSequence.Count - 1;
            int remainingColors = gameSequence.Count - playerSequence.Count;

            if (playerSequence[currentIndex] != gameSequence[currentIndex])
            {
                InstructionMessage = $"Vous avez cliqué sur {colorItem.Name}. Mauvaise réponse.";
                Message = $"Perdu ! Score final : {Score}";
                return;
            }

            if (remainingColors > 0)
            {
                InstructionMessage = $"Vous avez cliqué sur {colorItem.Name}. Il reste {remainingColors} couleur(s).";
            }
            else
            {
                InstructionMessage = $"Vous avez cliqué sur {colorItem.Name}. Séquence réussie !";
                Score++;
                Level++;
                await Task.Delay(800);
                await NextRound();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}