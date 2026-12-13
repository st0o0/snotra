using Snotra.Lookup;

namespace Snotra.Tests.Lookup;

public sealed class TokenizerTests
{
    [Fact]
    public void Words_are_runs_of_letters_and_digits_with_their_start()
    {
        var words = Tokenizer.Words("Use `net10`, not C#!");

        Assert.Equal([new Word("Use", 0), new Word("net10", 5), new Word("not", 13), new Word("C", 17)], words);
    }

    [Theory]
    [InlineData("Backoff", new[] { "backoff" })]
    [InlineData("IValidateOptions", new[] { "ivalidateoption", "validate", "option" })]
    [InlineData("BackoffSupervisor", new[] { "backoffsupervisor", "backoff", "supervisor" })]
    [InlineData("HTTPClient", new[] { "httpclient", "http", "client" })]
    [InlineData("llms", new[] { "llm" })]
    [InlineData("ISetup1", new[] { "isetup1", "setup1" })]
    public void A_word_gives_its_whole_form_and_the_parts_of_an_identifier(string word, string[] expected)
    {
        Assert.Equal(expected, Tokenizer.Forms(word));
    }

    [Fact]
    public void A_dotted_name_is_three_words()
    {
        var forms = Tokenizer.Words("Directory.Build.props").SelectMany(w => Tokenizer.Forms(w.Text));

        Assert.Equal(["directory", "build", "prop"], forms);
    }

    [Theory]
    [InlineData("actors", "actor")]
    [InlineData("actor", "actor")]
    [InlineData("policies", "policy")]
    [InlineData("class", "class")]
    [InlineData("is", "is")]
    [InlineData("bus", "bus")]
    [InlineData("ties", "tie")]
    public void A_plural_folds_to_its_singular(string word, string expected)
    {
        Assert.Equal(expected, Tokenizer.Fold(word));
    }
}
