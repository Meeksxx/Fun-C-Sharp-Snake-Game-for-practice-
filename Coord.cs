public class Coord
{
    public int X {get; set;}
    public int Y {get; set;}
    
    public Coord(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    public override bool Equals(object? obj)
    {
        if ((obj == null) || !GetType().Equals(obj.GetType()))
        {
            return false;
        }
        else
        {
            Coord other = (Coord) obj;
            return X == other.X && Y == other.Y; 
        }
        
        
           
    }

    public void ApplyMovementDirection(Direction direction)
    {
        switch (direction)
        {
            case Direction.left:
                X--;
                break;
            case Direction.right:
                X++;
                break;
            case Direction.up:
                Y--;
                break;
            case Direction.down:
                Y++;
                break;
        }
    }
}
