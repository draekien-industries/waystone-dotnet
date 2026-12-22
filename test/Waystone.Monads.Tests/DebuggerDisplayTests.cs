namespace Waystone.Monads;

using System;
using System.Diagnostics;
using System.Reflection;
using Options;
using Results;
using Shouldly;
using Xunit;

public sealed class DebuggerDisplayTests
{
    [Theory]
    [InlineData(typeof(Some<>), "Some({Value})")]
    [InlineData(typeof(None<>), "None")]
    [InlineData(typeof(Ok<,>), "Ok({Value})")]
    [InlineData(typeof(Err<,>), "Err({Value})")]
    public void EachCaseDeclaresItsDebuggerDisplay(Type type, string expected) =>
        type.GetCustomAttribute<DebuggerDisplayAttribute>()
           .ShouldNotBeNull()
           .Value.ShouldBe(expected);

    [Fact]
    public void ToStringDoesNotIncludeTheContainedValue()
    {
        Option.Some(5).ToString()
           .ShouldBe("Some { IsSome = True, IsNone = False }");
        Option.None<int>().ToString()
           .ShouldBe("None { IsSome = False, IsNone = True }");
        Result.Ok<int, string>(5).ToString()
           .ShouldBe("Ok { IsOk = True, IsErr = False }");
        Result.Err<int, string>("boom").ToString()
           .ShouldBe("Err { IsOk = False, IsErr = True }");
    }
}
