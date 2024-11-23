namespace SGT3V.ProMaze.Runtime
{
    public enum WallState : byte
    {
        None = 0,
        N = 2,
        E = 4,
        All = N | E
    }
}
