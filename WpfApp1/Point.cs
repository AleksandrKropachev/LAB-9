using System;

namespace WpfApp1
{
    internal class Point
    {
        private double _x;
        private double _y;

        public double X
        {
            get { return _x; }
            set { _x = value; }
        }

        public double Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public Point()
        {
            _x = 0;
            _y = 0;
        }

        public Point(double x, double y)
        {
            if (double.IsNaN(x) || double.IsInfinity(x))
            {
                x = 0;
            }

            if (double.IsNaN(y) || double.IsInfinity(y))
            {
                y = 0;
            }

            _x = x;
            _y = y;
        }

        public Point(Point p)
        {
            if (p == null)
            {
                _x = 0;
                _y = 0;
            }
            else
            {
                X = p.X;
                Y = p.Y;
            }
        }

        public double DistanceToOrigin()
        {
            return Math.Sqrt(_x * _x + _y * _y);
        }

        public static explicit operator int(Point p)
        {
            return (int)p.X;
        }

        public static implicit operator double(Point p)
        {
            return p.Y;
        }

        public static Point operator --(Point p)
        {
            return new Point(
                p._x - 1,
                p._y - 1);
        }

        public static Point operator !(Point p)
        {
            return new Point(
                p._y,
                p._x);
        }

        public static Point operator -(Point p, int value)
        {
            return new Point(
                p._x - value,
                p._y);
        }

        public static Point operator -(int value, Point p)
        {
            return new Point(
                p._x,
                p._y - value);
        }

        public static double operator -(Point p, Point p1)
        {
            return Math.Sqrt(
                (p._x - p1._x) * (p._x - p1._x) +
                (p._y - p1._y) * (p._y - p1._y));
        }

        public override string ToString()
        {
            return $"Point: x = {_x}, y = {_y}";
        }
    }
}