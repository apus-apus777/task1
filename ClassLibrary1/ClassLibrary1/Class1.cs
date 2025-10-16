using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public interface IFigure
    {
        double S();
    }
    public class Triangle : IFigure
    {
        double a, b, c;
        public Triangle(double _a, double _b, double _c) 
        {
            if ((_a <= 0.0) || (_b <= 0.0) || (_c <= 0.0)) throw new InvalidOperationException("Сторона должна быть больше нуля");
            a = _a;
            b = _b;
            c = _c;
        }
        public double S() 
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p*(p-a)*(p-b)*(p-c));
        }
        public bool IsRightAngled() 
        {
            double A = a * a;
            double B = b * b;
            double C = c * c;
            return (A == B + C) || (B == A + C) || (C == A + B);
        }
    }

    public class Circle : IFigure
    {
        double r;
        public Circle(double _r) 
        {
            if (_r<=0.0) throw new InvalidOperationException("Радиус должен быть больше нуля");
            r = _r;
        }
        public double S()
        {
            return Math.PI * r*r;
        }
    }
}
