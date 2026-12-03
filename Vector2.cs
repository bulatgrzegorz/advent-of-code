namespace adventOfCode;

public struct Vector2(int x, int y)
{
    public readonly int X = x;
    public readonly int Y = y;
    
    public Vector2 Rotate90Cw() => new(Y, -X);
    public bool IsSameBut90(Vector2 vector)
    {
        for (var i = 0; i < 3; i++)
        {
            if(X == vector.X && Y == vector.Y) return true;
            vector = vector.Rotate90Cw();
        }
        
        return false;
    }
}