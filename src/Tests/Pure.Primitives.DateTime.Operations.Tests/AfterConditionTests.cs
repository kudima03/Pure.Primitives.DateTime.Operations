using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;

namespace Pure.Primitives.DateTime.Operations.Tests;

public sealed record AfterConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new AfterCondition(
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

        IBool equality = new AfterCondition(
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesTrueResultOnAscending()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new AfterCondition(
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

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingOneSame()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new AfterCondition(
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
    public void TakesNegativeResultOnDescending()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new AfterCondition(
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

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllDescendingOneSame()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new AfterCondition(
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
    public void TakesPositiveResultOnAscendingNanoseconds()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));
        INumber<ushort> one = new UShort(1);

        IBool equality = new AfterCondition(
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(1))),
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(2)))
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new AfterCondition(new CurrentDateTime());
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new AfterCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new RandomDateTime()).Equals(
                new AfterCondition(new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new RandomDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new RandomDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new RandomDateTime()).ToString()
        );
    }
}
