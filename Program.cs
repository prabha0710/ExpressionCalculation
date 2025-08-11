using System;

class ExpressionCalculation
{
	public static double CalculateExpression(string strExpression)
	{
		string[]  Tokens = ExpressionToken(strExpression);
		string[]  PostfixTokens = ToPostfix( Tokens);
		return CalculatePostfix( PostfixTokens);
	}

	static string[] ExpressionToken(string strExpression)
	{
		string strWithoutSpaces = strExpression.Replace(" ", "");
		string[]  TempTokens = new string[100];
		int nTokenCount = 0;
		string strCurrentNumber = "";

		foreach(char chCurrent in strWithoutSpaces)
		{
			if(char.IsDigit(chCurrent) || chCurrent == '.')
			{
				strCurrentNumber += chCurrent;
			}
			else
			{
				if(strCurrentNumber != "")
				{
					 TempTokens[nTokenCount++] = strCurrentNumber;
					strCurrentNumber = "";
				}
				 TempTokens[nTokenCount++] = chCurrent.ToString();
			}
		}

		if(strCurrentNumber != "")
		{
			 TempTokens[nTokenCount++] = strCurrentNumber;
		}

		string[]  FinalTokens = new string[nTokenCount];
		for(int nIndex = 0; nIndex < nTokenCount; nIndex++)
			 FinalTokens[nIndex] =  TempTokens[nIndex];

		return  FinalTokens;
	}

	static string[] ToPostfix(string[]  Tokens)
	{
		string[]  Output = new string[ Tokens.Length];
		int nOutCount = 0;
		string[]  Stack = new string[ Tokens.Length];
		int nTop = -1;

		foreach(string strToken in  Tokens)
		{
			if(double.TryParse(strToken, out _))
			{
				 Output[nOutCount++] = strToken;
			}
			else if(strToken == "(")
			{
				 Stack[++nTop] = strToken;
			}
			else if(strToken == ")")
			{
				while(nTop >= 0 &&  Stack[nTop] != "(")
					 Output[nOutCount++] =  Stack[nTop--];
				nTop--;
			}
			else
			{
				while(nTop >= 0 && Precedence( Stack[nTop]) >= Precedence(strToken))
					 Output[nOutCount++] =  Stack[nTop--];
				 Stack[++nTop] = strToken;
			}
		}

		while(nTop >= 0)
			 Output[nOutCount++] =  Stack[nTop--];

		Array.Resize(ref  Output, nOutCount);
		return  Output;
	}

	static int Precedence(string strOperator)
	{
		if(strOperator == "+" || strOperator == "-")
			return 1;
		else if(strOperator == "*" || strOperator == "/")
			return 2;
		return 0;
	}

	static double CalculatePostfix(string[]  Postfix)
	{
		Stack<double> stackDValues = new Stack<double>();

		foreach(string strToken in  Postfix)
		{
			if(double.TryParse(strToken, out double dNumber))
			{
				stackDValues.Push(dNumber);
			}
			else
			{
				double dB = stackDValues.Count > 0 ? stackDValues.Pop() : 0;
				double dA = stackDValues.Count > 0 ? stackDValues.Pop() : 0;
				double dResult = 0;

				switch(strToken)
				{
					case "+":
						dResult = dA + dB;
						break;
					case "-":
						dResult = dA - dB;
						break;
					case "*":
						dResult = dA * dB;
						break;
					case "/":
						dResult = dB != 0 ? dA / dB : 0;
						break;
					default:
						throw new InvalidOperationException($"Unknown operator '{strToken}'");
				}

				stackDValues.Push(dResult);
			}
		}

		return stackDValues.Count > 0 ? stackDValues.Pop() : 0;
	}
}

class Program
{
	static void Main()
	{
		string strExpr = "3 + (2 * 4) - 5 / (1 + 1)";
		Console.WriteLine(ExpressionCalculation.CalculateExpression(strExpr));
	}
}
