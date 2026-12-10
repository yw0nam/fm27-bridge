using RecipeCheck;
using Xunit;

namespace Fm27Bridge.Tests;

public class RecipeBlocksTests
{
    [Theory]
    [InlineData("```json\n{\"path\": \"Human.Club\", \"fields\": [\"OverallBalance\", \"TransferBudget\"], \"max\": 5}\n```",
        "Human.Club", new[] { "OverallBalance", "TransferBudget" }, 5)]
    [InlineData("```json\n{\"path\": \"Human.NumberUnreadMessages\"}\n```",
        "Human.NumberUnreadMessages", new string[0], null)]
    [InlineData("  ```json\n  {\"path\": \"Human.Club\"}\n  ```", "Human.Club", new string[0], null)]
    public void FencedJsonBlocksBecomeRecipes(string markdown, string path, string[] fields, int? max)
    {
        var recipe = Assert.Single(RecipeBlocks.Parse(markdown));

        Assert.Equal(path, recipe.Path);
        Assert.Equal(fields, recipe.Fields);
        Assert.Equal(max, recipe.Max);
    }

    [Theory]
    [InlineData("```\n{\"path\": \"Human.Club\"}\n```")]
    [InlineData("Read `{\"path\": \"Human.Club\"}` for the club.")]
    public void OtherFencesAndInlineSpansAreNotRecipes(string markdown)
    {
        Assert.Empty(RecipeBlocks.Parse(markdown));
    }

    [Fact]
    public void TheSkillDocsHoldOnlyValidRecipes()
    {
        var total = 0;
        foreach (var file in Directory.GetFiles(SkillsDir(), "*.md"))
            total += RecipeBlocks.Parse(File.ReadAllText(file)).Count;

        Assert.InRange(total, 1, int.MaxValue);
    }

    [Theory]
    [InlineData("```json\n{ not json }\n```", "line 3: recipe is not valid JSON")]
    [InlineData("```json\n{\"path\": \"Human.Club\", \"field\": [\"OverallBalance\"]}\n```", "line 3: unknown key \"field\"")]
    [InlineData("```json\n{\"path\": \"\"}\n```", "line 3: path must be a non-empty string")]
    [InlineData("```json\n{\"path\": \"Human.Club\", \"max\": 0}\n```", "line 3: max must be an integer 1..100")]
    [InlineData("```json\n{\"path\": \"Human.Club\", \"max\": 101}\n```", "line 3: max must be an integer 1..100")]
    [InlineData("```JSON\n{\"path\": \"Human.Club\"}\n```", "line 3: fence info must be exactly json")]
    [InlineData("```json title=\"club\"\n{\"path\": \"Human.Club\"}\n```", "line 3: fence info must be exactly json")]
    [InlineData("```json\n{\"path\": \"Human.Club\"}", "line 3: fence is not terminated")]
    public void AnInvalidRecipeNamesItsLine(string block, string message)
    {
        var error = Assert.Throws<FormatException>(() => RecipeBlocks.Parse("Intro.\n\n" + block));

        Assert.Equal(message, error.Message);
    }

    private static string SkillsDir()
    {
        for (var dir = AppContext.BaseDirectory; dir != null; dir = Path.GetDirectoryName(dir))
        {
            var skills = Path.Combine(dir, "plugin", "skills", "fm27");
            if (Directory.Exists(skills)) return skills;
        }
        throw new DirectoryNotFoundException("plugin/skills/fm27 not found above the test output");
    }
}
