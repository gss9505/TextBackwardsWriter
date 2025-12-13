namespace WriteTextBackwards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //Initial values of both = 0
            label2.Text = "Characters: 0 Words: 0";
            //Split by space to count words
            string[] splittedWords = richTextBox2.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            richTextBox2.TextChanged += (s, e) =>
            {
                //Count characters excluding spaces
                int charCount = 0;
                foreach (char c in richTextBox2.Text)
                {
                    if (c != ' ')
                        charCount++;
                }
                // Count words
                int wordCount = richTextBox2.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                label2.Text = $"Characters: {charCount} Words: {wordCount}";
            };

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Reverse the text
            string originalText = richTextBox2.Text;
            richTextBox2.Text = "";
            richTextBox2.Text = new string(originalText.Reverse().ToArray());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Clear the text
            richTextBox2.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Reverse the order of words
            string originalText = richTextBox2.Text;
            richTextBox2.Text = "";
            string[] splittedWords = originalText.Split(' ');
            Array.Reverse(splittedWords);
            richTextBox2.Text = string.Join(" ", splittedWords);
        }
    }
}
