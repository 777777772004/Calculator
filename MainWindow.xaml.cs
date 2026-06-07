using System;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorApp
{
    public partial class MainWindow : Window
    {
        double firstNumber = 0;
        string operation = "";
        bool isNewEntry = false;

        public MainWindow()
        {
            InitializeComponent();

            StandardPanel.Visibility = Visibility.Visible;
            ScientificPanel.Visibility = Visibility.Collapsed;
            ProgrammerPanel.Visibility = Visibility.Collapsed;

            ModeCombo.SelectedIndex = 0;
        }

       
        private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StandardPanel == null ||
                ScientificPanel == null ||
                ProgrammerPanel == null ||
                ModeCombo == null)
                return;

            if (ModeCombo.SelectedIndex == 0)
            {
                StandardPanel.Visibility = Visibility.Visible;
                ScientificPanel.Visibility = Visibility.Collapsed;
                ProgrammerPanel.Visibility = Visibility.Collapsed;
            }
            else if (ModeCombo.SelectedIndex == 1)
            {
                StandardPanel.Visibility = Visibility.Collapsed;
                ScientificPanel.Visibility = Visibility.Visible;
                ProgrammerPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                StandardPanel.Visibility = Visibility.Collapsed;
                ScientificPanel.Visibility = Visibility.Collapsed;
                ProgrammerPanel.Visibility = Visibility.Visible;
            }
        }

      
        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (Display.Text == "0" || isNewEntry)
            {
                Display.Text = btn.Content.ToString();
                isNewEntry = false;
            }
            else
            {
                Display.Text += btn.Content.ToString();
            }
        }

        
        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(Display.Text, out firstNumber))
            {
                Display.Text = "Error";
                return;
            }

            Button btn = sender as Button;
            operation = btn.Content.ToString();
            isNewEntry = true;
        }

      
        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(Display.Text, out double secondNumber))
            {
                Display.Text = "Error";
                return;
            }

            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    result = firstNumber - secondNumber;
                    break;

                case "*":
                    result = firstNumber * secondNumber;
                    break;

                case "/":
                    if (secondNumber == 0)
                    {
                        Display.Text = "Cannot divide by 0";
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            Display.Text = result.ToString();
            isNewEntry = true;
        }

       
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewEntry = false;
        }

        private void Scientific_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(Display.Text, out double num))
            {
                Display.Text = "Error";
                return;
            }

            Button btn = sender as Button;

            switch (btn.Content.ToString())
            {
                case "sin":
                    Display.Text = Math.Sin(num).ToString();
                    break;

                case "cos":
                    Display.Text = Math.Cos(num).ToString();
                    break;

                case "tan":
                    Display.Text = Math.Tan(num).ToString();
                    break;

                case "sqrt":
                    Display.Text = Math.Sqrt(num).ToString();
                    break;

                case "log":
                    Display.Text = Math.Log10(num).ToString();
                    break;

                case "ln":
                    Display.Text = Math.Log(num).ToString();
                    break;

                case "pi":
                    Display.Text = Math.PI.ToString();
                    break;
            }

            isNewEntry = true;
        }

        
        private void Programmer_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (btn.Content.ToString() == "BIN" ||
                btn.Content.ToString() == "HEX" ||
                btn.Content.ToString() == "OCT" ||
                btn.Content.ToString() == "DEC")
            {
                if (!int.TryParse(Display.Text, out int num))
                {
                    Display.Text = "Error";
                    return;
                }

                switch (btn.Content.ToString())
                {
                    case "BIN":
                        Display.Text = Convert.ToString(num, 2);
                        break;

                    case "HEX":
                        Display.Text = num.ToString("X");
                        break;

                    case "OCT":
                        Display.Text = Convert.ToString(num, 8);
                        break;

                    case "DEC":
                        Display.Text = num.ToString();
                        break;
                }

                isNewEntry = true;
                return;
            }

            if (!int.TryParse(Display.Text, out int value))
            {
                Display.Text = "Error";
                return;
            }

            isNewEntry = true;
        }
    }
}