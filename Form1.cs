
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace CalculatorApp
{

    public partial class Form1 : Form
    {

        private string currentCalculation = "";
        List<Token> tokens = new List<Token>();

        private string currentNumber = "";
        public Form1()
        {
            
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 300;
            textOutput.Width = 250;
            textOutput.Text = "0";
            currentCalculation = "0";
        }
        private void button_click(object sender, EventArgs e)
        {

        }


        private void EnterNumbers(object sender, EventArgs e)
        {
            currentCalculation = textOutput.Text;

            if (currentCalculation == "0" && (sender as Button).Text == "0" )
            {
                currentCalculation = "0";
            }
            else if(tokens.Count == 0) {
                currentCalculation = (sender as Button).Text;
                textOutput.Text = currentCalculation;
                currentNumber = (sender as Button).Text;
                tokens.Add(new Token(TokenType.Number, currentNumber));
            }
            else if (tokens[tokens.Count - 1].Type != TokenType.Number)
            {
                currentCalculation += (sender as Button).Text;
                textOutput.Text = currentCalculation;
                currentNumber = (sender as Button).Text;
                tokens.Add(new Token(TokenType.Number, currentNumber));
            }
            else if (tokens[tokens.Count - 1].Type == TokenType.Number)
            {

                if ((sender as Button).Text == "." && !tokens[tokens.Count - 1].Value.Contains(".") || (sender as Button).Text == "0" && tokens[tokens.Count - 1].Value != "0" || (sender as Button).Text != "0" && (sender as Button).Text != ".")
                {
                    currentCalculation += (sender as Button).Text;
                    tokens[tokens.Count - 1].Value += (sender as Button).Text;
                    textOutput.Text = currentCalculation;
                }                
            }
            currentCalculation = "";
        }

        private void button_Equals_click(object sender, EventArgs e)
        {
            string formattedCalculation = currentCalculation.ToString();
            try
            {
                if (tokens.Count != 0 || tokens[tokens.Count - 1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.Constant || tokens[tokens.Count - 1].Type == TokenType.Factorial)
                {
                    currentCalculation = Token.Evaluate(tokens);
                    textOutput.Text = currentCalculation;
                    tokens.Clear();
                    currentNumber = currentCalculation;
                    tokens.Add(new Token(TokenType.Number, currentNumber));
                }
                currentCalculation = "";
            }
            catch (Exception ex)
            {
                textOutput.Text = "ERROR" + ex;
                currentCalculation = "";
            }
        }

        private void button_Clear_click(object sender, EventArgs e)
        {
            tokens.Clear();
            textOutput.Text = "0";
        }

        private void button_clearEntery_click(object sender, EventArgs e)
        {
            if (tokens.Count > 0)
            {
                string txt = textOutput.Text;
                currentCalculation = tokens[tokens.Count - 1].Value;
                txt = txt.Substring(0, txt.Length - currentCalculation.Length);
                textOutput.Text = txt;
                tokens.RemoveAt(tokens.Count - 1);
            }
            currentCalculation = "";
        }
        private void button_Back(object sender, EventArgs e)
        {
            if (tokens.Count > 0)
            {
                if (tokens[tokens.Count - 1].Type == TokenType.Number)
                {
                    currentCalculation = tokens[tokens.Count - 1].Value;
                    if (currentCalculation.Length == 1)
                    {
                        tokens.RemoveAt(tokens.Count - 1);
                    }
                    else {
                        currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1, 1);
                        tokens[tokens.Count - 1].Value = currentCalculation;
                    }
                }
                else
                {
                    tokens.RemoveAt(tokens.Count - 1);
                }
                currentCalculation = textOutput.Text;
                currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1, 1);
                textOutput.Text = currentCalculation;
            }
            
        }
        private void textOutput_TextChanged(object sender, EventArgs e)
        {
            if (tokens.Count == 0)
                return;

            int openParens = tokens.Count(t => t.Type == TokenType.LeftParen);
            int closeParens = tokens.Count(t => t.Type == TokenType.RightParen);

            if ( tokens[tokens.Count-1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.Constant || tokens[tokens.Count - 1].Type == TokenType.Factorial)
            {
                textOutput.ForeColor = Color.Black;
            }
            else
            {
                textOutput.ForeColor = Color.Red;
            }
            if (openParens != closeParens)
            {
                textOutput.ForeColor = Color.Red;
            }
        }

        private void standardToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Width = 300;
            textOutput.Width = 250;
        }

        private void scientificToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 575;
            textOutput.Width = 525;

        }


        private void AddTokenAndUpdate(Token token, string displayText = null)
        {
            tokens.Add(token);
            currentCalculation += displayText ?? token.Value;
            textOutput.Text = currentCalculation;
        }

        private void autoCorrect()
        {
            if (tokens.Count == 0)
                return;
            Token lastToken = tokens[^1];

            switch (lastToken.Type)
            {
                case TokenType.Number:
                case TokenType.Constant:
                    AddTokenAndUpdate(new Token(TokenType.Operator, "*"));
                    break;

                case TokenType.RightParen:
                    AddTokenAndUpdate(new Token(TokenType.Operator, "+"));
                    break;

                case TokenType.Factorial:
                    AddTokenAndUpdate(new Token(TokenType.Operator, "+"));
                    break;
            }
        }



        private void button_Op_Click(object sender, EventArgs e)
        {
            if (tokens.Count == 0)
            {
                currentCalculation = "";
                textOutput.Text = "";
            }

            string buttonTxt = (sender as Button).Text;
            currentCalculation = textOutput.Text;

            switch (buttonTxt)
            {
                case "x²":
                    if (tokens.Count == 0)
                        break;
                    else if (tokens[tokens.Count - 1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.Constant || tokens[tokens.Count - 1].Type == TokenType.RightParen)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Function, "^"));
                        AddTokenAndUpdate(new Token(TokenType.Number, "2"));
                    }
                    break;
                case "x³":
                    if (tokens.Count == 0)
                        break;
                    else if (tokens[tokens.Count - 1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.Constant || tokens[tokens.Count - 1].Type == TokenType.RightParen)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Function, "^"));
                        AddTokenAndUpdate(new Token(TokenType.Number, "3"));
                    }
                    break;
                case "n!":
                    if (tokens.Count != 0  && tokens[tokens.Count - 1].Type == TokenType.Number && !tokens[tokens.Count - 1].Value.Contains("."))
                    {
                        AddTokenAndUpdate(new Token(TokenType.Factorial, "!"));
                    }
                    break;
                case "sin":
                case "cos":
                case "tan":
                case "sinh":
                case "cosh":
                case "tanh":
                    autoCorrect();
                    if (tokens.Count == 0  || tokens[tokens.Count - 1].Type == TokenType.Operator)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Function, buttonTxt));                       
                    }
                    break;

                case "EXP":
                    if (tokens.Count == 0 )
                    {
                        AddTokenAndUpdate(new Token(TokenType.Number, "10"));
                        AddTokenAndUpdate(new Token(TokenType.Function, "^"));
                    }
                    else if (tokens[tokens.Count - 1].Type == TokenType.Number)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Operator, "+"));
                        AddTokenAndUpdate(new Token(TokenType.Number, "10"));
                        AddTokenAndUpdate(new Token(TokenType.Function, "^"));
                    }
                    break;
                case "√":
                    buttonTxt = "sqrt";
                    if (tokens.Count == 0)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Operator, buttonTxt));
                    }
                    else if (tokens[tokens.Count - 1].Type != TokenType.Function)
                    {
                        autoCorrect();
                        AddTokenAndUpdate(new Token(TokenType.Operator, buttonTxt));
                    }
                    break;

                case "1/x":
                    if (tokens.Count == 0)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Number, "1"));
                        AddTokenAndUpdate(new Token(TokenType.Operator, "/"));
                    }
                    else if (tokens[tokens.Count - 1].Type != TokenType.Function)
                    {
                        autoCorrect();
                        AddTokenAndUpdate(new Token(TokenType.Number, "1"));
                        AddTokenAndUpdate(new Token(TokenType.Operator, "/"));
                    }
                    break;

                case "+":
                case "-":
                    if (tokens.Count == 0 || tokens[tokens.Count - 1].Type != TokenType.Function && tokens[tokens.Count - 1].Type != TokenType.Operator) {
                        AddTokenAndUpdate(new Token(TokenType.Operator, buttonTxt));
                    }
                    break;
                case "/":
                case "*":
                case "^":
                    if (tokens.Count != 0)
                    {
                        if (tokens[tokens.Count - 1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.RightParen || tokens[tokens.Count - 1].Type == TokenType.Constant)
                        {
                            AddTokenAndUpdate(new Token(TokenType.Operator, buttonTxt));
                        }
                    }
                    break;
                case "ln":
                case "log":
                    if (tokens.Count == 0)
                    {
                        AddTokenAndUpdate(new Token(TokenType.Function, buttonTxt));
                    }
                    else if (tokens[tokens.Count - 1].Type != TokenType.Function)
                    {
                        autoCorrect();
                        AddTokenAndUpdate(new Token(TokenType.Function, buttonTxt));
                    }
                    break;
                case "(":
                    if (tokens.Count != 0)
                    {
                        autoCorrect();
                    }
                    AddTokenAndUpdate(new Token(TokenType.LeftParen, buttonTxt));
                    break;
                case ")":
                    
                    if (tokens.Count > 1)
                    {
                        int countLeftParen = tokens.Count(t => t.Type == TokenType.LeftParen);
                        int countRightParen = tokens.Count(t => t.Type == TokenType.RightParen);
                        if (countRightParen >= countLeftParen)
                        {
                            return;
                        }

                        if (tokens[tokens.Count - 1].Type == TokenType.Number || tokens[tokens.Count - 1].Type == TokenType.Constant || tokens[tokens.Count - 1].Type == TokenType.Factorial)
                        {
                            AddTokenAndUpdate(new Token(TokenType.RightParen, buttonTxt));
                        }
                    }
                    break;
                case "pi":
                    if (tokens.Count != 0)
                    {
                        autoCorrect();
                    }
                    AddTokenAndUpdate(new Token(TokenType.Constant, "pi"));
                  break;
                case "e":
                    if (tokens.Count != 0)
                    {
                        autoCorrect();
                    }
                    AddTokenAndUpdate(new Token(TokenType.Constant, buttonTxt));
                    break;
                case "%":
                    if (tokens.Count != 0 && tokens[tokens.Count - 1].Type == TokenType.Number )
                    {
                        AddTokenAndUpdate(new Token(TokenType.Function, "%"));
                    }
                    break;
            }

        }
         
            
    }

}
