using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using ConsoleApp1.models;
using ConsoleApp1.models.Specialcards;

namespace WinForms_balatro
{
    public partial class Form1 : Form
    {
        private const int HandSize = 8;
        private const int MaxCardsPlayed = 5;
        private readonly Deck deck = new(new CardFactory());
        private readonly Round round;
        private readonly PokerHandEvaluator evaluator = new();
        private readonly List<Card> hand = new();

        public Form1()
        {
            InitializeComponent();
            round = new Round(deck);
            StartRound();
        }

        private void StartRound()
        {
            round.StartNewRound();
            hand.Clear();
            DrawCards(HandSize);
            messageLabel.Text = "Selecteer kaarten en kies een actie.";
            RefreshGame();
        }

        private void DrawCards(int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                Card? card = deck.Draw();
                if (card != null)
                    hand.Add(card);
            }
        }

        private void RefreshGame()
        {
            scoreLabel.Text = $"Score: {round.Score}/{Round.TargetScore}";
            handsLabel.Text = $"Handen: {round.HandsLeft}";
            discardsLabel.Text = $"Weggooien: {round.DiscardsLeft}";
            deckLabel.Text = $"Deck: {deck.Count} kaarten";

            handPanel.Controls.Clear();
            foreach (Card card in hand)
            {
                Button cardButton = CreateCardButton(card);
                handPanel.Controls.Add(cardButton);
            }

            bool roundFinished = round.Score >= Round.TargetScore || round.HandsLeft <= 0;
            bool canPlay = !roundFinished;
            playButton.Enabled = canPlay;
            discardButton.Enabled = canPlay && round.DiscardsLeft > 0;
            newRoundButton.Visible = roundFinished;
        }

        private Button CreateCardButton(Card card)
        {
            Button button = new()
            {
                Width = 95,
                Height = 125,
                Margin = new Padding(5),
                Tag = card,
                Text = $"{card.RankName}\n{GetSuitSymbol(card.Suit)}\n{GetCardType(card)}\n{card.Chips} chips",
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = GetSuitColor(card.Suit),
                UseVisualStyleBackColor = false
            };
            button.Click += CardButton_Click;
            return button;
        }

        private void CardButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not Card)
                return;

            bool selected = button.BackColor == Color.Gold;
            int selectedCount = handPanel.Controls.Cast<Button>()
                .Count(cardButton => cardButton.BackColor == Color.Gold);

            if (!selected && selectedCount >= MaxCardsPlayed)
            {
                messageLabel.Text = "Je kunt maximaal vijf kaarten selecteren.";
                return;
            }

            button.BackColor = selected ? GetSuitColor(((Card)button.Tag).Suit) : Color.Gold;
            messageLabel.Text = selected ? "Kaart gedeselecteerd." : "Kaart geselecteerd.";
        }

        private void playButton_Click(object? sender, EventArgs e)
        {
            List<Card> selected = GetSelectedCards();
            if (selected.Count == 0)
            {
                messageLabel.Text = "Selecteer minimaal één kaart om te spelen.";
                return;
            }

            HandResult result = evaluator.Evaluate(selected);
            int bonusMult = selected.OfType<MultiCard>().Sum(card => card.BonusMult);
            int glassMult = selected.OfType<Glass>().Aggregate(1, (current, card) => current * card.Times);
            int chips = result.BaseChips + selected.Sum(card => card.Chips);
            int totalMult = (result.Mult + bonusMult) * glassMult;
            int points = chips * totalMult;

            round.Score += points;
            round.HandsLeft--;
            RemoveSelectedCards(selected);
            DrawCards(selected.Count);

            messageLabel.Text = $"{result.HandName}: +{points} punten ({chips} chips x {totalMult}).";
            FinishOrRefreshRound();
        }

        private void discardButton_Click(object? sender, EventArgs e)
        {
            List<Card> selected = GetSelectedCards();
            if (selected.Count == 0)
            {
                messageLabel.Text = "Selecteer minimaal één kaart om weg te gooien.";
                return;
            }

            if (round.DiscardsLeft <= 0)
            {
                messageLabel.Text = "Je hebt geen keer weggooien meer over.";
                return;
            }

            RemoveSelectedCards(selected);
            DrawCards(selected.Count);
            round.DiscardsLeft--;
            messageLabel.Text = $"{selected.Count} kaart(en) vervangen.";
            RefreshGame();
        }

        private void newRoundButton_Click(object? sender, EventArgs e)
        {
            StartRound();
        }

        private void btnQuit_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                this,
                "Weet je zeker dat je het spel wilt afsluiten?",
                "Spel afsluiten",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Close();
        }

        private List<Card> GetSelectedCards()
        {
            return handPanel.Controls.Cast<Button>()
                .Where(button => button.BackColor == Color.Gold && button.Tag is Card)
                .Select(button => (Card)button.Tag!)
                .ToList();
        }

        private void RemoveSelectedCards(List<Card> selected)
        {
            foreach (Card card in selected)
                hand.Remove(card);
        }

        private void FinishOrRefreshRound()
        {
            if (round.Score >= Round.TargetScore)
                messageLabel.Text += " Ronde gewonnen!";
            else if (round.HandsLeft <= 0)
                messageLabel.Text += " Game over.";

            RefreshGame();
        }

        private static string GetSuitSymbol(Suit suit)
        {
            return suit switch
            {
                Suit.Hearts => "♥",
                Suit.Diamonds => "♦",
                Suit.Clubs => "♣",
                _ => "♠"
            };
        }

        private static Color GetSuitColor(Suit suit)
        {
            return suit is Suit.Hearts or Suit.Diamonds ? Color.MistyRose : Color.Azure;
        }

        private static string GetCardType(Card card)
        {
            return card switch
            {
                MultiCard => "Multi",
                Glass => "Glass",
                _ => ""
            };
        }
    }
}