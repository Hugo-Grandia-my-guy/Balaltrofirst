namespace WinForms_balatro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            titleLabel = new Label();
            scoreLabel = new Label();
            handsLabel = new Label();
            discardsLabel = new Label();
            deckLabel = new Label();
            handPanel = new FlowLayoutPanel();
            playButton = new Button();
            discardButton = new Button();
            newRoundButton = new Button();
            messageLabel = new Label();
            btnQuit = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.Location = new Point(28, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(235, 41);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "MINI BALATRO";
            // 
            // scoreLabel
            // 
            scoreLabel.AutoSize = true;
            scoreLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            scoreLabel.Location = new Point(30, 82);
            scoreLabel.Name = "scoreLabel";
            scoreLabel.Size = new Size(132, 28);
            scoreLabel.TabIndex = 1;
            scoreLabel.Text = "Score: 0/300";
            // 
            // handsLabel
            // 
            handsLabel.AutoSize = true;
            handsLabel.Location = new Point(30, 120);
            handsLabel.Name = "handsLabel";
            handsLabel.Size = new Size(76, 20);
            handsLabel.TabIndex = 2;
            handsLabel.Text = "Handen: 5";
            // 
            // discardsLabel
            // 
            discardsLabel.AutoSize = true;
            discardsLabel.Location = new Point(160, 120);
            discardsLabel.Name = "discardsLabel";
            discardsLabel.Size = new Size(101, 20);
            discardsLabel.TabIndex = 3;
            discardsLabel.Text = "Weggooien: 3";
            // 
            // deckLabel
            // 
            deckLabel.AutoSize = true;
            deckLabel.Location = new Point(310, 120);
            deckLabel.Name = "deckLabel";
            deckLabel.Size = new Size(118, 20);
            deckLabel.TabIndex = 4;
            deckLabel.Text = "Deck: 52 kaarten";
            // 
            // handPanel
            // 
            handPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            handPanel.AutoScroll = true;
            handPanel.Location = new Point(30, 165);
            handPanel.Name = "handPanel";
            handPanel.Padding = new Padding(5);
            handPanel.Size = new Size(940, 170);
            handPanel.TabIndex = 5;
            handPanel.WrapContents = false;
            // 
            // playButton
            // 
            playButton.Location = new Point(30, 365);
            playButton.Name = "playButton";
            playButton.Size = new Size(180, 45);
            playButton.TabIndex = 6;
            playButton.Text = "Speel hand";
            playButton.UseVisualStyleBackColor = true;
            playButton.Click += playButton_Click;
            // 
            // discardButton
            // 
            discardButton.Location = new Point(225, 365);
            discardButton.Name = "discardButton";
            discardButton.Size = new Size(180, 45);
            discardButton.TabIndex = 7;
            discardButton.Text = "Gooi kaarten weg";
            discardButton.UseVisualStyleBackColor = true;
            discardButton.Click += discardButton_Click;
            // 
            // newRoundButton
            // 
            newRoundButton.Location = new Point(420, 365);
            newRoundButton.Name = "newRoundButton";
            newRoundButton.Size = new Size(180, 45);
            newRoundButton.TabIndex = 8;
            newRoundButton.Text = "Nieuwe ronde";
            newRoundButton.Visible = false;
            newRoundButton.UseVisualStyleBackColor = true;
            newRoundButton.Click += newRoundButton_Click;
            // 
            // messageLabel
            // 
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(30, 440);
            messageLabel.Name = "messageLabel";
            messageLabel.Size = new Size(239, 20);
            messageLabel.TabIndex = 9;
            messageLabel.Text = "Selecteer kaarten en kies een actie.";
            // 
            // btnQuit
            // 
            btnQuit.Location = new Point(650, 365);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(136, 45);
            btnQuit.TabIndex = 10;
            btnQuit.Text = "Afsluiten";
            btnQuit.UseVisualStyleBackColor = true;
            btnQuit.Click += btnQuit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 500);
            Controls.Add(btnQuit);
            Controls.Add(messageLabel);
            Controls.Add(newRoundButton);
            Controls.Add(discardButton);
            Controls.Add(playButton);
            Controls.Add(handPanel);
            Controls.Add(deckLabel);
            Controls.Add(discardsLabel);
            Controls.Add(handsLabel);
            Controls.Add(scoreLabel);
            Controls.Add(titleLabel);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Balatro";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label titleLabel;
        private Label scoreLabel;
        private Label handsLabel;
        private Label discardsLabel;
        private Label deckLabel;
        private FlowLayoutPanel handPanel;
        private Button playButton;
        private Button discardButton;
        private Button newRoundButton;
        private Label messageLabel;
        private Button btnQuit;
    }
}
