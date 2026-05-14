# 🚀 Epistemic – Azure SQL + Google OAuth Setup Guide

Follow these steps in order. Total time: ~20 minutes.

---

## PART 1 — Create Azure SQL Database

### Step 1.1 — Create Azure Account
1. Go to **https://portal.azure.com**
2. Sign in or create a free account (₹13,500 free credits for 30 days)

### Step 1.2 — Create a SQL Server
1. In Azure Portal → click **"Create a resource"**
2. Search **"SQL Database"** → click **Create**
3. Fill in:
   - **Subscription**: Your subscription
   - **Resource Group**: Click "Create new" → name it `epistemic-rg`
   - **Database name**: `EpistemicDB`
   - **Server**: Click "Create new server"
     - Server name: `epistemic-server` (must be globally unique)
     - Location: `East Asia` or nearest to you
     - Authentication: **SQL Authentication**
     - Admin login: `epistemicadmin`
     - Password: `EpistemicP@ss2025!` (save this!)
4. **Compute + storage**: Choose **Basic** (cheapest, ~$5/month)
5. Click **Review + Create** → **Create**
6. Wait ~3 minutes for deployment

### Step 1.3 — Configure Firewall
1. Go to your SQL Server → **Networking**
2. Under **Firewall rules** → click **"Add your client IP"**
3. Also toggle **"Allow Azure services and resources to access this server"** → ON
4. Click **Save**

### Step 1.4 — Get Your Connection String
1. Go to **EpistemicDB** database → **Connection strings**
2. Copy the **ADO.NET** connection string. It looks like:
   ```
   Server=tcp:epistemic-server.database.windows.net,1433;
   Initial Catalog=EpistemicDB;
   Persist Security Info=False;
   User ID=epistemicadmin;
   Password={your_password};
   MultipleActiveResultSets=False;
   Encrypt=True;
   TrustServerCertificate=False;
   Connection Timeout=30;
   ```
3. Replace `{your_password}` with your actual password

### Step 1.5 — Update appsettings.json
Open `Epistemic/appsettings.json` and paste your connection string:

```json
{
  "ConnectionStrings": {
    "AzureSQL": "Server=tcp:epistemic-server.database.windows.net,1433;Initial Catalog=EpistemicDB;Persist Security Info=False;User ID=epistemicadmin;Password=EpistemicP@ss2025!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

---

## PART 2 — Create EF Core Migration & Apply to Azure SQL

### Step 2.1 — Install EF Core CLI Tools
Open terminal in the `Epistemic` project folder:
```bash
dotnet tool install --global dotnet-ef
dotnet restore
```

### Step 2.2 — Create Initial Migration
```bash
cd Epistemic
dotnet ef migrations add InitialCreate --output-dir Data/Migrations
```
This generates C# migration files in `Data/Migrations/`.

### Step 2.3 — Apply Migration to Azure SQL
```bash
dotnet ef database update
```
This runs all migration files against your Azure SQL database and creates all tables:
- `Users` (ApplicationUser — email, password hash, profile)
- `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `UserTokens`
- `UserProgresses` (tutorial completion tracking)
- `QuizAttempts` (quiz score history)

### Step 2.4 — Verify in Azure Portal
1. Go to Azure Portal → EpistemicDB → **Query editor**
2. Login with your SQL credentials
3. Run: `SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES`
4. You should see all the tables listed above ✅

---

## PART 3 — Set Up Google OAuth

### Step 3.1 — Create Google Cloud Project
1. Go to **https://console.cloud.google.com/**
2. Click the project dropdown → **New Project**
   - Project name: `Epistemic`
   - Click **Create**

### Step 3.2 — Enable Google+ API
1. In your new project → **APIs & Services** → **Library**
2. Search "Google+ API" → Enable it
3. Also enable "Google Identity" / "People API"

### Step 3.3 — Configure OAuth Consent Screen
1. **APIs & Services** → **OAuth consent screen**
2. Select **External** → Create
3. Fill in:
   - App name: `Epistemic`
   - User support email: your email
   - Developer contact: your email
4. Click **Save and Continue** through all steps
5. Add test users: your Gmail address

### Step 3.4 — Create OAuth 2.0 Credentials
1. **APIs & Services** → **Credentials** → **+ Create Credentials** → **OAuth client ID**
2. Application type: **Web application**
3. Name: `Epistemic Web App`
4. **Authorized redirect URIs** — add both:
   ```
   https://localhost:5001/signin-google
   http://localhost:5000/signin-google
   ```
5. Click **Create**
6. Copy your **Client ID** and **Client Secret**

### Step 3.5 — Add to appsettings.json
```json
{
  "Authentication": {
    "Google": {
      "ClientId": "123456789-abcdefgh.apps.googleusercontent.com",
      "ClientSecret": "GOCSPX-your_secret_here"
    }
  }
}
```

---

## PART 4 — Run the Application

### Step 4.1 — Run with Azure SQL + Google Auth
```bash
cd Epistemic
dotnet restore
dotnet run
```

On startup you will see:
```
✅ Azure SQL Database migrated successfully.
Now listening on: https://localhost:5001
```

### Step 4.2 — Test Registration (saves to Azure SQL)
1. Go to `https://localhost:5001/signup`
2. Fill in your details → Continue
3. Pick topics → Continue
4. Confirm → Create Account

Check it saved: Azure Portal → EpistemicDB → Query editor:
```sql
SELECT Id, Email, FirstName, LastName, CreatedAt FROM Users
```

### Step 4.3 — Test Login (reads from Azure SQL)
1. Go to `https://localhost:5001/login`
2. Enter your registered email and password
3. Click Sign In → redirected to home ✅

### Step 4.4 — Test Google Login
1. Click "Google" button on login page
2. Browser redirects to Google → select your account
3. Google redirects back → user saved to Azure SQL
4. You're logged in ✅

---

## PART 5 — Production Deployment (Optional)

### Deploy to Azure App Service
```bash
# Install Azure CLI
# Login
az login

# Create App Service plan
az appservice plan create --name epistemic-plan --resource-group epistemic-rg --sku B1 --is-linux

# Create Web App
az webapp create --resource-group epistemic-rg --plan epistemic-plan --name epistemic-app --runtime "DOTNET|8.0"

# Set connection string
az webapp config connection-string set \
  --resource-group epistemic-rg \
  --name epistemic-app \
  --settings AzureSQL="YOUR_CONNECTION_STRING" \
  --connection-string-type SQLAzure

# Deploy
dotnet publish -c Release -o ./publish
az webapp deploy --resource-group epistemic-rg --name epistemic-app --src-path ./publish
```

Update Google OAuth redirect URI to your production URL:
```
https://epistemic-app.azurewebsites.net/signin-google
```

---

## Tables Created in Azure SQL

| Table | Purpose |
|-------|---------|
| `Users` | All user accounts (local + Google OAuth) |
| `Roles` | User roles (Admin, User) |
| `UserRoles` | Many-to-many: user↔role |
| `UserClaims` | Additional user claims |
| `UserLogins` | OAuth logins (Google accounts linked) |
| `UserTokens` | Password reset, 2FA tokens |
| `UserProgresses` | Tutorial topic completion per user |
| `QuizAttempts` | Quiz scores and history per user |

---

## Troubleshooting

| Error | Fix |
|-------|-----|
| `Cannot connect to server` | Check firewall: add your IP in Azure Portal |
| `Login failed for user` | Check username/password in connection string |
| `Google ClientId not configured` | Add to appsettings.json |
| `redirect_uri_mismatch` | Add `https://localhost:5001/signin-google` in Google Console |
| `Migration already applied` | Normal — EF Core skips already-applied migrations |
| `No database provider configured` | Check connection string key matches `"AzureSQL"` in Program.cs |

---

## Security Notes

⚠️ **Never commit appsettings.json with real credentials to Git!**

Instead, use **User Secrets** for development:
```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:AzureSQL" "your_connection_string"
dotnet user-secrets set "Authentication:Google:ClientId" "your_client_id"
dotnet user-secrets set "Authentication:Google:ClientSecret" "your_secret"
```

For production, use **Azure Key Vault** or **Environment Variables**.
