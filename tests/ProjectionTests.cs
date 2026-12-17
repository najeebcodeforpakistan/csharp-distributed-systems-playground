public class ProjectionTests
{
    [Fact]
    public void GapRequiresRedelivery()
    {
        var p = new Projection();
        var later = new Credit("A", 2, 10);
        Assert.Equal(Delivery.Gap, p.Apply(later));
        Assert.Equal(0, p.Balance("A"));
        p.Apply(new("A", 1, 30));
        Assert.Equal(Delivery.Applied, p.Apply(later));
        Assert.Equal(40, p.Balance("A"));
    }

    [Fact]
    public void ConcurrentCopiesApplyOnce()
    {
        var p = new Projection();
        Parallel.For(0, 100, i => { p.Apply(new("A", 1, 10)); });
        Assert.Equal(10, p.Balance("A"));
        Assert.Equal(Delivery.Duplicate, p.Apply(new("A", 1, 10)));
        Assert.Equal(Delivery.Conflict, p.Apply(new("A", 1, 50)));
        Assert.Equal(Delivery.Applied, p.Apply(new("B", 1, 10)));
    }

    [Fact]
    public void OverflowDoesNotConsumeVersion()
    {
        var p = new Projection();
        p.Apply(new("A", 1, long.MaxValue - 1));
        Assert.Throws<OverflowException>(() => p.Apply(new("A", 2, 2)));
        Assert.Equal(Delivery.Applied, p.Apply(new("A", 2, 1)));
    }
}
