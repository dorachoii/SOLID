// LSP(Liskov's Substitution Principle)
// Derived or child classes must be substitutable for their base or parent classes.

// Rectangle(Parent) - Square(Child)

class Rectangle
{
    protected double width, height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public virtual double Area() => width * height;
    double GetWidth() => width;
    public double GetHeight() => height;
    public virtual void SetWidth(double w) => width = w;
    void SetHeight(double h) => height = h;
}

// 위반 예시
// Rectangle : SetWidth, SetHeight가 독립적
// Square : SetWidth에서 SetHeight도 해버림, 따라서 Rectangle에 기대하는 바를 수행하지 못함 
class Square: Rectangle
{
    public Square(double size): base(size, size){}
    
    public override void SetWidth(double w) => width = height = w;
}