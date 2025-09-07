namespace poc_tracking.Models.Configuration
{
    /// <summary>
    /// Configuration settings for Clerk authentication
    /// </summary>
    public class ClerkConfiguration
    {
        public const string SectionName = "Clerk";

        /// <summary>
        /// Clerk publishable key for frontend authentication
        /// </summary>
        public string PublishableKey { get; set; } = string.Empty;

        /// <summary>
        /// Clerk secret key for backend API verification
        /// </summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>
        /// Clerk webhook secret for webhook verification
        /// </summary>
        public string WebhookSecret { get; set; } = string.Empty;

        /// <summary>
        /// Clerk application ID
        /// </summary>
        public string ApplicationId { get; set; } = string.Empty;
    }
}
