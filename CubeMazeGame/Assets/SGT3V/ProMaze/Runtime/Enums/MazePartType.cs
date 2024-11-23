namespace SGT3V.ProMaze.Runtime
{
    [System.Flags]
    public enum MazePartType: byte
    {
        None = 0,
        InnerWall = 2,
        OuterWall = 4,
        InnerOuterWall = InnerWall | OuterWall,
        Pillar = 8,
        Floor = 16,
        Ceiling = 32,
        FloorCeiling = Floor | Ceiling
    }
}