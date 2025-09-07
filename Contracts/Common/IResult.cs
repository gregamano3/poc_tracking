namespace poc_tracking.Contracts.Common
{
    /// <summary>
    /// Generic result interface for operation outcomes
    /// </summary>
    /// <typeparam name="T">The result data type</typeparam>
    public interface IResult<T>
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        bool IsSuccess { get; }

        /// <summary>
        /// The result data
        /// </summary>
        T? Data { get; }

        /// <summary>
        /// Error message if the operation failed
        /// </summary>
        string? ErrorMessage { get; }

        /// <summary>
        /// Exception if the operation failed
        /// </summary>
        Exception? Exception { get; }
    }

    /// <summary>
    /// Non-generic result interface for operation outcomes without data
    /// </summary>
    public interface IResult
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        bool IsSuccess { get; }

        /// <summary>
        /// Error message if the operation failed
        /// </summary>
        string? ErrorMessage { get; }

        /// <summary>
        /// Exception if the operation failed
        /// </summary>
        Exception? Exception { get; }
    }
}
