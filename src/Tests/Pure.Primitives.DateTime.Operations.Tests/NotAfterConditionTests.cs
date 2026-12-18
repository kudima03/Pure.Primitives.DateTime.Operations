using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.DateTime;

namespace Pure.Primitives.DateTime.Operations.Tests;

public sealed record NotAfterConditionTests
{
    [Fact]
    public void TakesPositiveResultOnSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new NotAfterCondition(
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnTwoSameValues()
    {
        IDate currentDate = new CurrentDateSnapshot();

        IBool equality = new NotAfterCondition(
            new DateTime(currentDate),
            new DateTime(currentDate)
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscending()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new NotAfterCondition(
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

        IBool equality = new NotAfterCondition(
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

        IBool equality = new NotAfterCondition(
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
    public void TakesPositiveResultOnAllDescendingOneSame()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));

        IBool equality = new NotAfterCondition(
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

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingNanoseconds()
    {
        IDate date = new Date.Date(new DateOnly(2000, 1, 1));
        INumber<ushort> one = new UShort(1);

        IBool equality = new NotAfterCondition(
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(1))),
            new DateTime(date, new Time.Time(one, one, one, one, one, new UShort(2)))
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new NotAfterCondition(new CurrentDateTime());
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new NotAfterCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomDateTime()).Equals(
                new NotAfterCondition(new RandomDateTime())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomDateTime()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomDateTime()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new RandomDateTime()).ToString()
        );
    }
}
