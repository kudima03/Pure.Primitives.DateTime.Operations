using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;
using Pure.Primitives.Time;

namespace Pure.Primitives.DateTime.Operations.Tests;

public sealed record NotEqualConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();
        ITime currentTime = new CurrentTimeSnapshot();

        IBool equality = new NotEqualCondition(
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime)
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new NotEqualCondition(
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDifferentValues()
    {
        IBool equality = new NotEqualCondition(
            new RandomDateTimeCollection(new UShort(10))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnAllSameOneDifferentValue()
    {
        IDate currentDate = new CurrentDateSnapshot();
        ITime currentTime = new CurrentTimeSnapshot();

        IBool equality = new NotEqualCondition(
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new DateTime(currentDate, currentTime),
            new RandomDateTime()
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnSingleElementInCollection()
    {
        IBool equality = new NotEqualCondition(new CurrentDateTime());
        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new NotEqualCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new RandomDateTime()).Equals(
                new NotEqualCondition(new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new RandomDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new RandomDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new RandomDateTime()).ToString()
        );
    }
}
