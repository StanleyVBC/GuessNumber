// GuessNumber Game
// This program lets the user guess a number within a dynamic range.
// NumericUpDown, TextBoxes, and TrackBars are linked for min, max, and current guess.
// Buttons for Start, Guess, and New Game control the gameplay.

using System;
using System.Windows.Forms;

namespace GuessNumber
{
    public partial class Form1 : Form
    {
        private int secretNumber; // The number to guess
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();

            // Initialize numericUpDown
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 100;
            numericUpDown1.Value = 1;

            // Initialize textboxes
            textBox1.Text = numericUpDown1.Minimum.ToString(); // min
            textBox2.Text = numericUpDown1.Maximum.ToString(); // max
            textBox3.Text = numericUpDown1.Value.ToString();   // current guess
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;

            // Initialize trackBars
            trackBar1.Minimum = 1; trackBar1.Maximum = 100; trackBar1.Value = 1; // min control
            trackBar2.Minimum = 1; trackBar2.Maximum = 100; trackBar2.Value = 100; // max control
            trackBar3.Minimum = 1; trackBar3.Maximum = 100; trackBar3.Value = 1; // guess control

            // Initialize label
            label1.Text = "Use trackBars to adjust min, max, and guess.";

            // Wire up events
            trackBar1.Scroll += trackBar1_Scroll;
            trackBar2.Scroll += trackBar2_Scroll;
            trackBar3.Scroll += trackBar3_Scroll;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
        }

        // START button → generate secret number within current min/max
        private void button1_Click(object sender, EventArgs e)
        {
            int min = (int)numericUpDown1.Minimum;
            int max = (int)numericUpDown1.Maximum;

            secretNumber = random.Next(min, max + 1); // inclusive max

            label1.Text = $"Game started! Guess a number between {min} and {max}.";
            label1.ForeColor = System.Drawing.Color.Black;

            numericUpDown1.Value = min;
            trackBar3.Value = (int)numericUpDown1.Value;
        }

        // GUESS button → check guess and show feedback
        private void button2_Click(object sender, EventArgs e)
        {
            int userGuess = (int)numericUpDown1.Value;

            if (userGuess < secretNumber)
            {
                label1.Text = "Too low! Try again.";
                label1.ForeColor = System.Drawing.Color.Black;
            }
            else if (userGuess > secretNumber)
            {
                label1.Text = "Too high! Try again.";
                label1.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                label1.Text = $"🎉 Correct! The number was {secretNumber}.";
                label1.ForeColor = System.Drawing.Color.Green;
            }
        }

        // NEW GAME button → reset everything
        private void button3_Click(object sender, EventArgs e)
        {
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 100;
            numericUpDown1.Value = 1;

            textBox1.Text = numericUpDown1.Minimum.ToString();
            textBox2.Text = numericUpDown1.Maximum.ToString();
            textBox3.Text = numericUpDown1.Value.ToString();

            trackBar1.Value = 1;
            trackBar2.Value = 100;
            trackBar3.Value = 1;

            label1.Text = "New game ready. Click START.";
            label1.ForeColor = System.Drawing.Color.Black;
        }

        // numericUpDown1 → updates textBox3 and trackBar3 live
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            int value = (int)numericUpDown1.Value;
            textBox3.Text = value.ToString();
            trackBar3.Value = value;
        }

        // TrackBar1 → adjust minimum
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int min = trackBar1.Value;
            numericUpDown1.Minimum = min;
            textBox1.Text = min.ToString();

            if (numericUpDown1.Value < min) numericUpDown1.Value = min;
        }

        // TrackBar2 → adjust maximum
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            int max = trackBar2.Value;
            numericUpDown1.Maximum = max;
            textBox2.Text = max.ToString();

            if (numericUpDown1.Value > max) numericUpDown1.Value = max;
        }

        // TrackBar3 → set current guess
        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            int guess = trackBar3.Value;

            if (guess < (int)numericUpDown1.Minimum) guess = (int)numericUpDown1.Minimum;
            if (guess > (int)numericUpDown1.Maximum) guess = (int)numericUpDown1.Maximum;

            numericUpDown1.Value = guess;
            textBox3.Text = guess.ToString();
        }
    }
}
