namespace poc_tracking.Contracts.Common
{
    /// <summary>
    /// Interface for caching operations
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Gets a value from the cache
        /// </summary>
        /// <typeparam name="T">The type of the cached value</typeparam>
        /// <param name="key">The cache key</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The cached value if found, null otherwise</returns>
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// Sets a value in the cache
        /// </summary>
        /// <typeparam name="T">The type of the value to cache</typeparam>
        /// <param name="key">The cache key</param>
        /// <param name="value">The value to cache</param>
        /// <param name="expiration">Optional expiration time</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a value from the cache
        /// </summary>
        /// <param name="key">The cache key</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes multiple values from the cache
        /// </summary>
        /// <param name="keys">The cache keys</param>
        /// <param name="cancellationToken">Cancellation token</param>
        Task RemoveAsync(IEnumerable<string> keys, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a key exists in the cache
        /// </summary>
        /// <param name="key">The cache key</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if the key exists, false otherwise</returns>
        Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>
        /// Clears all cache entries
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        Task ClearAsync(CancellationToken cancellationToken = default);
    }
}
