namespace RestWithASPNET10.Services
{
    public class MathService
    {
        public decimal Sum(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber + secondNumber;
        }

        public decimal Subtraction(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber - secondNumber;
        }

        public decimal Multiplication(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber * secondNumber;
        }

        public decimal Division(decimal firstNumber, decimal secondNumber)
        {
            if (secondNumber == 0) throw new DivideByZeroException();
            return firstNumber / secondNumber;
        }

        public decimal Mean(decimal firstNumber, decimal secondNumber)
        {
            return (firstNumber + secondNumber) / 2;
        }

        public double SquareRoot(decimal number)
        {
            if (number < 0) throw new ArgumentOutOfRangeException(
                "Cannot calculate square root of a negative number.");
            return Math.Sqrt((double)number);
        }
    }
}