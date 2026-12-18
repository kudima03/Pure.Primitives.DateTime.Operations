using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;

namespace Pure.Primitives.DateTime.Operations.Tests;

public sealed record BeforeConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new BeforeCondition(
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new BeforeCondition(
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscending()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new BeforeCondition(
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 2))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 2, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 2, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 2, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(2, 1, 1, 1, 1))),
            new DateTime(
                new Date.Date(new DateOnly(2000, 1, 2)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 2, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 3, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2001, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2002, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            )
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingOneSame()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new BeforeCondition(
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 2))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 2, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 2, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 2, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(2, 1, 1, 1, 1))),
            new DateTime(
                new Date.Date(new DateOnly(2000, 1, 2)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 2, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 3, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2001, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2002, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2002, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            )
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescending()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new BeforeCondition(
            new DateTime(
                new Date.Date(new DateOnly(2002, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2001, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 3, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 2, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 1, 2)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(date, new Time.Time(new TimeOnly(2, 1, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 2, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 2, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 2, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 1)))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllDescendingOneSame()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new BeforeCondition(
            new DateTime(
                new Date.Date(new DateOnly(2002, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2001, 1, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 3, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 2, 1)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(
                new Date.Date(new DateOnly(2000, 1, 2)),
                new Time.Time(new TimeOnly(1, 1, 1, 1, 1))
            ),
            new DateTime(date, new Time.Time(new TimeOnly(2, 1, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 2, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 2, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 2, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 1))),
            new DateTime(date, new Time.Time(new TimeOnly(1, 1, 1, 1, 1)))
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingNanoseconds()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));
        INumber<ushort> one = new UShort(1);

        IBool equality = new BeforeCondition(
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(2))),
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(1)))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new BeforeCondition(new CurrentDateTime());
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new BeforeCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new BeforeCondition(new RandomDateTime()).Equals(
                new BeforeCondition(new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new BeforeCondition(new RandomDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new BeforeCondition(new RandomDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new BeforeCondition(new RandomDateTime()).ToString()
        );
    }
}
