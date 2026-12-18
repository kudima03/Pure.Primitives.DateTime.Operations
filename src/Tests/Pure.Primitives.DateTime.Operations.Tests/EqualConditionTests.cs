using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;
using Pure.Primitives.Time;

namespace Pure.Primitives.DateTime.Operations.Tests;

public sealed record EqualConditionTests
{
    [Fact]
    public void TakesPositiveResultOnSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();
        ITime currentTime = new CurrentTimeSnapshot();

        IBool equality = new EqualCondition(
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime)
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnTwoSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new EqualCondition(
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnDifferentValues()
    {
        IBool equality = new EqualCondition(new RandomDateTimeCollection(new UShort(10)));

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllSameOneDifferentValue()
    {
        IDate currentDate = new CurrentDateSnapshot();
        ITime currentTime = new CurrentTimeSnapshot();

        IBool equality = new EqualCondition(
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new RandomDateTime()
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new EqualCondition(new CurrentDateTime());
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new EqualCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EqualCondition(new RandomDateTime()).Equals(
                new EqualCondition(new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EqualCondition(new RandomDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EqualCondition(new RandomDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new EqualCondition(new RandomDateTime()).ToString()
        );
    }
}
