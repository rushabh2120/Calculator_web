using UnityEngine;
using UnityEngine.UI;
using System;
using System.Data; 

public class Calculator : MonoBehaviour
{
    [Header("UI Reference")]
    public Text DisplayText; 

    private string expression = "";

    // Number Buttons (0-9)
    public void No0() => Expressions("0");
    public void No1() => Expressions("1");
    public void No2() => Expressions("2");
    public void No3() => Expressions("3");
    public void No4() => Expressions("4");
    public void No5() => Expressions("5");
    public void No6() => Expressions("6");
    public void No7() => Expressions("7");
    public void No8() => Expressions("8");
    public void No9() => Expressions("9");

    // Operator Buttons (+ - * /)
    public void Addition() => Expressions("+");
    public void Subtraction() => Expressions("-");
    public void Multiply() => Expressions("*");
    public void Division() => Expressions("/");

    private void Expressions(string value)
    {
        if (expression.Length > 0)
        {
            char last = expression[expression.Length - 1];
            if (IsOperator(last) && IsOperator(value[0]))
                return;
        }
        if (DisplayText.text == "0" && !IsOperator(value[0]))
            expression = value;
        else
            expression += value;

        DisplayText.text = expression;
    }
    private bool IsOperator(char c)
    {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }
    // Decimal Button
    public void Decimal()
    {
        string[] parts = expression.Split('+', '-', '*', '/');
        string lastPart = parts[parts.Length - 1];
        if (!lastPart.Contains("."))
        {
            expression += ".";
            DisplayText.text = expression;
        }
    }
    // Clears current input
    public void Clear()
    {
        expression = "";
        DisplayText.text = "0";
    }
    // Clear Everything
    public void CE()
    {
        expression = "";
        DisplayText.text = "0";
    }
    // Backspace
    public void Backspace()
    {
        if (expression.Length > 0)
        {
            expression = expression.Remove(expression.Length - 1);
            DisplayText.text = expression.Length > 0 ? expression : "0";
        }
    }
    // Both sign (+/-)
    public void BothOperations()
    {
        // Negate last number only
        string[] parts = expression.Split('+', '-', '*', '/');
        if (parts.Length > 0)
        {
            string last = parts[parts.Length - 1];
            if (last.Length > 0)
            {
                if (expression.EndsWith(last))
                {
                    expression = expression.Substring(0, expression.Length - last.Length);
                    expression += (-1 * float.Parse(last)).ToString();
                    DisplayText.text = expression;
                }
            }
        }
    }
    // Evaluate Expression (=)
    public void Operations()
    {
        try
        {
            DataTable dt = new DataTable();
            var result = dt.Compute(expression, "");

            DisplayText.text = result.ToString();
            expression = result.ToString(); 
        }
        catch (Exception)
        {
            DisplayText.text = "Error";
            expression = "";
        }
    }
}
