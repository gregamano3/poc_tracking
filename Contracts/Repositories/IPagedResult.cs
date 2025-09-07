namespace poc_tracking.Contracts.Repositories
{
    /// <summary>
    /// Interface for paginated results
    /// </summary>
    /// <typeparam name="T">The type of items in the result</typeparam>
    public interface IPagedResult<T>
    {
        /// <summary>
        /// The items in the current page
        /// </summary>
        IEnumerable<T> Items { get; }

        /// <summary>
        /// Current page number (1-based)
        /// </summary>
        int PageNumber { get; }

        /// <summary>
        /// Number of items per page
        /// </summary>
        int PageSize { get; }

        /// <summary>
        /// Total number of items across all pages
        /// </summary>
        int TotalCount { get; }

        /// <summary>
        /// Total number of pages
        /// </summary>
        int TotalPages { get; }

        /// <summary>
        /// Indicates if there is a previous page
        /// </summary>
        bool HasPreviousPage { get; }

        /// <summary>
        /// Indicates if there is a next page
        /// </summary>
        bool HasNextPage { get; }
    }
}
