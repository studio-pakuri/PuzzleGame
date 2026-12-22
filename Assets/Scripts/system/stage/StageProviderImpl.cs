public readonly struct StageProviderImpl : IStageProvider
{
    readonly FloorLayer floor;
    readonly BoardState board;
    public StageProviderImpl(IFloorView floor, IBoardView board)
    {
        this.floor = new(floor);
        this.board = new(board);
    }

    public IBoardView GetBoardView() => board;

    public IFloorView GetFloorView() => floor;
}