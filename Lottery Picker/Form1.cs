using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Lottery_Picker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // This initializes all the form components (buttons, labels, etc.)
            InitializeComponent();
        }

        // This method is triggered when the "Generate" button is clicked
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Set the maximum value for the lottery draw (1 to 49 inclusive)
            int max = 50;

            // Create a new Random object to generate random numbers
            Random rand = new Random();

            // Use a HashSet to store unique numbers (no duplicates allowed)
            HashSet<int> numbers = new HashSet<int>();

            // Keep generating numbers until we have 6 unique values
            while (numbers.Count < 6)
            {
                // Generate a random number between 1 and 49
                int num = rand.Next(1, max);

                // Add the number to the set (duplicates are automatically ignored)
                numbers.Add(num);
            }

            // Sort the numbers in ascending order
            var sortedNumbers = numbers.OrderBy(n => n).ToArray();

            // Display the sorted numbers in the label, separated by spaces
            lblNumbers.Text = string.Join(" ", sortedNumbers);
        }
    }
}
