namespace DelegatesAndLINQ
{
    public class Rectangle
    {
        // TODO 1: private double length; private double breadth;
        private double _length, _breadth;

        // TODO 2: Length property — get and set as expression bodies
        public double Length
        {
            get => _length;
            set => _length = value;
        }

        // TODO 3: Breadth property — get and set as expression bodies
        public double Breadth
        {
            get => _breadth;
            set => _breadth = value;
        }

        // TODO 4: GetArea() => ...
        public double GetArea() => _length * _breadth;
        
        // TODO 5: GetPerimeter() => ...   (new method: 2 * (length + breadth))
        public double GetPerimeter() => 2*(_length*_breadth);

        // TODO 6: ShowDetails() => ...
        public string ShowDetails() => $"Length: {_length}, Breadth: {_breadth}";
    }
}