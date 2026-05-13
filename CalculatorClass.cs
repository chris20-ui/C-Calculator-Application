using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApplication { 
      public delegate T Formula<T>(T arg1, T arg2);

internal class CalculatorClass
{
    public double GetSum(double x, double y) => x + y;
    public double GetDifference(double x, double y) => x - y;
    public double GetProduct(double x, double y) => x * y;
    public double GetQuotient(double x, double y)
    {
        if (y == 0) throw new DivideByZeroException("Cannot divide by zero.");
        return x / y;
    }

    private Formula<double> _calculateEvent;
    public event Formula<double> CalculateEvent
    {
        add { _calculateEvent += value; Console.WriteLine("Added the Delegate"); }
        remove { _calculateEvent -= value; Console.WriteLine("Removed the Delegate"); }
    }

    public double Execute(double x, double y)
    {
        if (_calculateEvent == null) throw new InvalidOperationException("No operation selected.");
        return _calculateEvent.Invoke(x, y);
    }

    public void Clear()
    {
        _calculateEvent = null;
    }
}
}
