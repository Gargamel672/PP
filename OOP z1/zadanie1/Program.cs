//Написать класс Rectangle, задающий прямоугольник с указанными 
//координатами левого верхнего угла, шириной и высотой, а также свойствами, 
//позволяющими узнать периметр и площадь прямоугольника.
//Обеспечить нахождение объекта в заведомо корректном состоянии (отрицательные значения недопустимы).
//Написать программу, демонстрирующую использование данного прямоугольника.

using System;

class Rectangle
{
    private int a;
    private int b;
    private int shirina;
    private int visota;

    public int A
    {
        get { return a; }
    }

    public int B
    {
        get { return b; }
    }

    public int Shirina
    {
        get { return shirina; }
    }

    public int Visota
    {
        get { return visota; }
    }

    public int Perimeter
    {
        get { return 2 * (shirina + visota); }
    }

    public int Ploshad
    {
        get { return shirina * visota; }
    }

    public Rectangle(int a, int b, int shirina, int visota)
    {
        if (shirina <= 0 || visota <= 0)
            throw new ArgumentException("Ширина и высота должны быть положительными!");

        this.a = a;
        this.b = b;
        this.shirina = shirina;
        this.visota = visota;
    }
}

class Program
{
    static void Main()
    {
        Rectangle rect = new Rectangle(5, 7, 8, 10);

        Console.WriteLine("Прямоугольник создан:");
        Console.WriteLine("Левый верхний угол: ({0}, {1})", rect.A, rect.B);
        Console.WriteLine("Ширина: {0}, высота: {1}", rect.Shirina, rect.Visota);
        Console.WriteLine("Периметр: {0}", rect.Perimeter);
        Console.WriteLine("Площадь: {0}", rect.Ploshad);
    }
}
