using Orchestra.Api.Modules.Import;

namespace Orchestra.Api.Tests.Import;

public sealed class ModelNameTests
{
    [Fact]
    public void The_adapter_is_the_part_before_the_first_colon()
    {
        var (adapter, model) = ModelName.Split("opencode:opencode-go/glm-5.3-flash");

        adapter.Should().Be("opencode");
        model.Should().Be("opencode-go/glm-5.3-flash");
    }

    [Fact]
    public void A_name_without_a_colon_has_no_adapter()
    {
        var (adapter, model) = ModelName.Split("opencode-go/deepseek-v4.1-flash");

        adapter.Should().BeNull();
        model.Should().Be("opencode-go/deepseek-v4.1-flash");
    }

    [Fact]
    public void An_empty_name_is_an_empty_model()
    {
        ModelName.Split(null).Should().Be((null, string.Empty));
        ModelName.Split("  ").Should().Be((null, string.Empty));
    }

    [Theory]
    [InlineData("opencode-go/deepseek-v4.1-flash", "deepseek-v4.1-flash")]
    [InlineData("opencode/deepseek-v4.1-flash-free", "deepseek-v4.1-flash")]
    [InlineData("freebuff/deepseek-v4.1-flash", "deepseek-v4.1-flash")]
    [InlineData("deepseek-v4.1-flash", "deepseek-v4.1-flash")]
    [InlineData("hy3", "hy3")]
    [InlineData("provider/model-free", "model")]
    public void The_base_name_is_after_the_last_route_without_one_trailing_free(string model, string expected)
    {
        ModelName.Base(model).Should().Be(expected);
    }

    [Theory]
    [InlineData("PASS", true)]
    [InlineData("NO_VERDICT", true)]
    [InlineData("FAIL", true)]
    [InlineData("hy3", false)]
    [InlineData("opencode-go/glm-5.3-flash", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Only_an_uppercase_verdict_word_counts_as_one(string? model, bool expected)
    {
        ModelName.IsVerdictWord(model).Should().Be(expected);
    }
}
