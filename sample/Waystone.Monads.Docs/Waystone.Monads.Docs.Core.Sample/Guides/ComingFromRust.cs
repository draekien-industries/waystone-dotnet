using Waystone.Monads.Options;

namespace Waystone.Monads.Docs.Core.Sample.Guides;

/// <summary>guides/coming-from-rust.md</summary>
internal static class ComingFromRustGuide
{
    internal static string Describe(Option<string> maybePatron)
    {
        #region coming-from-rust-exhaustive-switch
        string sponsor = maybePatron switch
        {
            Some<string>(var patron) => $"Sponsored by {patron}",
            None<string> => "No patron",
        };
        #endregion

        return sponsor;
    }
}
