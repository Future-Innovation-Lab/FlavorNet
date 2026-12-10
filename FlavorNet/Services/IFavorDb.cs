namespace FlavorNet.Services
{
    public interface IFavorDb
    {
        /// <summary>
        /// Scores every review that has no sentiment yet.
        /// <paramref name="progress"/> receives (reviews done, total reviews) after each one.
        /// </summary>
        Task UpdateAllSentiment(IProgress<(int Done, int Total)>? progress = null);
    }
}
