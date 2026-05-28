using HotChocolate.Execution;
using Microsoft.Extensions.DependencyInjection;

namespace Nntc.HotChocolate.Test;

public class TestReolverRequiredField
{
    public record Foo
    {
        public Bar? Bar { get; set; }
    }
    public record Bar
    {
        public string? Baz { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "xUnit1051:Calls to methods which accept CancellationToken should use TestContext.Current.CancellationToken", Justification = "<Pending>")]
    [Fact]
    public async Task ResolveObjectWithRequires__GetModifiedResponse()
	{
        var executor = await new ServiceCollection()
            .AddGraphQL()
            .AddQueryType(q => q
                .Field("foo")
                .Resolve(ctx => new[] { new Foo { Bar = new() } }.AsQueryable())
                .UseProjection()
                )
            .AddObjectType<Foo>(c =>
            {
                c.Field(f => f.Bar);
                c.Field("quux")
                    .Resolve(c => c.Parent<Foo>().Bar)
                    .ParentRequires<Foo>(f => f.Bar!);
            })
            .AddProjections()
            .BuildRequestExecutorAsync();
        var response = await executor.ExecuteAsync("""
            query { 
                foo { 
                    quux { 
                        baz 
                    }
                }
            }
            """);
        var operationResult = response.ExpectOperationResult();
        Assert.Empty(operationResult!.Errors);
    }
}


