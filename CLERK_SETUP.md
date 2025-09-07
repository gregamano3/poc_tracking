# Clerk Authentication Setup

This document explains how to set up Clerk authentication for the Trucking Tracking API.

## What You Need from Clerk

To connect your backend to Clerk, you'll need the following information from your Clerk dashboard:

### 1. Clerk Keys
- **Publishable Key** (`pk_test_...` or `pk_live_...`)
- **Secret Key** (`sk_test_...` or `sk_live_...`)
- **Webhook Secret** (`whsec_...`)

### 2. Application Information
- **Application ID** (found in your Clerk dashboard URL or settings)

## ✅ Your Configuration

Your Clerk credentials have been configured:
- **Publishable Key**: `pk_test_ZXF1aXBwZWQtcHVwLTgzLmNsZXJrLmFjY291bnRzLmRldiQ`
- **Secret Key**: `sk_test_aSrNrQNjrky3IpKiesujPnDY2trKorPdfOHSvwpRwt`
- **Webhook Secret**: `whsec_2pt3SGNaK/EyBmKqI5HFjHuTJLENBKoY`
- **Application ID**: `equipped-pup-83`
- **Frontend API**: `equipped-pup-83.accounts.dev`

## Configuration Steps

### 1. Update appsettings.json

Replace the placeholder values in `appsettings.json` and `appsettings.Development.json`:

```json
{
  "Clerk": {
    "PublishableKey": "pk_test_your_actual_publishable_key",
    "SecretKey": "sk_test_your_actual_secret_key",
    "WebhookSecret": "whsec_your_actual_webhook_secret",
    "ApplicationId": "your_actual_application_id"
  }
}
```

### 2. Set Up Clerk Webhooks

In your Clerk dashboard:

1. Go to **Webhooks** section
2. Create a new webhook endpoint: `https://your-api-domain.com/api/ClerkWebhook/user`
3. Select the following events:
   - `user.created`
   - `user.updated`
   - `user.deleted`
   - `organization.created`
   - `organization.updated`
   - `organization.deleted`
   - `organizationMembership.created`
   - `organizationMembership.updated`
   - `organizationMembership.deleted`
4. Copy the webhook secret and update your configuration

**Note**: Your webhook endpoint is already configured: `https://play.svix.com/in/e_Z6cKtgOVWTDe3bzq0a1gkGfm27t/`

### 3. Configure JWT Settings

The application is configured to validate JWT tokens from Clerk. Make sure your Clerk application is set up to issue JWT tokens.

## How It Works

### Authentication Flow
1. Frontend authenticates users through Clerk
2. Frontend sends JWT token in `Authorization: Bearer <token>` header
3. Backend validates the JWT token using Clerk's public keys
4. Backend extracts user information from the token

### User Synchronization
1. When a user is created/updated in Clerk, a webhook is sent to `/api/ClerkWebhook/user`
2. The webhook is verified using the webhook secret
3. User data is synchronized to the local database
4. The `User` table stores the Clerk user ID for reference

### Organization Management
1. Users can create organizations via `/api/Organizations` endpoint
2. Organization creator is assigned the "owner" role by default
3. Organization members are assigned "member" role by default
4. Organization membership changes are synced via webhooks

### Authorization
All API endpoints (except webhooks) require authentication. The `[Authorize]` attribute is applied to all controllers.

### Role-Based Access
- **Owner**: Full access to organization and all resources
- **Admin**: Administrative access (can be added later)
- **Member**: Default role for organization members

## Testing

### 1. Test Authentication
```bash
# Get a JWT token from your frontend after Clerk authentication
curl -H "Authorization: Bearer YOUR_JWT_TOKEN" \
     https://your-api-domain.com/api/orders
```

### 2. Test Webhook
```bash
# Test webhook endpoint (you'll need to set up proper webhook testing)
curl -X POST https://your-api-domain.com/api/ClerkWebhook/user \
     -H "Content-Type: application/json" \
     -H "svix-signature: YOUR_WEBHOOK_SIGNATURE" \
     -d '{"type":"user.created","data":{"id":"user_123","email":"test@example.com"}}'
```

## Security Notes

- Never commit real Clerk keys to version control
- Use environment variables or Azure Key Vault for production
- The webhook secret is used to verify webhook authenticity
- JWT tokens are validated against Clerk's public keys

## Troubleshooting

### Common Issues

1. **401 Unauthorized**: Check that your JWT token is valid and not expired
2. **Webhook verification failed**: Ensure the webhook secret matches your Clerk configuration
3. **User not found**: Check that the user has been synchronized via webhook

### Logs

Check the application logs for detailed error messages related to authentication and webhook processing.
