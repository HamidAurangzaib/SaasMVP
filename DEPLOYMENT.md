# Deployment Guide for Vesper SaaS MVP

This guide covers deploying the Vesper SaaS MVP application to production environments.

## Pre-Deployment Checklist

### Security Hardening
- [ ] Replace SHA256 password hashing with BCrypt or Argon2
- [ ] Add salt to password hashing
- [ ] Implement rate limiting on authentication endpoints
- [ ] Configure CORS policies
- [ ] Enable HTTPS enforcement
- [ ] Set secure cookie flags
- [ ] Add CSRF protection
- [ ] Implement input sanitization
- [ ] Add SQL injection protection (verify EF Core queries)
- [ ] Configure Content Security Policy (CSP)

### Configuration
- [ ] Move sensitive data to environment variables
- [ ] Configure production database connection string
- [ ] Set up email service (SendGrid, AWS SES, etc.)
- [ ] Configure logging (Application Insights, Serilog, etc.)
- [ ] Set up error tracking (Sentry, Raygun, etc.)
- [ ] Configure session timeout for production
- [ ] Set up backup strategy for database
- [ ] Configure CDN for static assets

### Code Quality
- [ ] Run code analysis and fix warnings
- [ ] Add comprehensive unit tests
- [ ] Add integration tests
- [ ] Perform security audit
- [ ] Review and optimize database queries
- [ ] Add database indexes for performance
- [ ] Implement caching strategy
- [ ] Optimize images and assets

## Deployment Options

### Option 1: Azure App Service (Recommended)

#### Prerequisites
- Azure account
- Azure CLI installed
- .NET 9.0 SDK

#### Steps

1. **Create Azure Resources**
```bash
# Login to Azure
az login

# Create resource group
az group create --name vesper-rg --location eastus

# Create PostgreSQL server
az postgres flexible-server create \
  --resource-group vesper-rg \
  --name vesper-db-server \
  --location eastus \
  --admin-user vesperadmin \
  --admin-password <STRONG_PASSWORD> \
  --sku-name Standard_B1ms \
  --tier Burstable \
  --version 14

# Create database
az postgres flexible-server db create \
  --resource-group vesper-rg \
  --server-name vesper-db-server \
  --database-name vesperdb

# Create App Service Plan
az appservice plan create \
  --name vesper-plan \
  --resource-group vesper-rg \
  --sku B1 \
  --is-linux

# Create Web App
az webapp create \
  --resource-group vesper-rg \
  --plan vesper-plan \
  --name vesper-saas-mvp \
  --runtime "DOTNET|9.0"
```

2. **Configure Connection String**
```bash
az webapp config connection-string set \
  --resource-group vesper-rg \
  --name vesper-saas-mvp \
  --settings DefaultConnection="Host=vesper-db-server.postgres.database.azure.com;Database=vesperdb;Username=vesperadmin;Password=<PASSWORD>;SSL Mode=Require" \
  --connection-string-type PostgreSQL
```

3. **Deploy Application**
```bash
# Publish the application
dotnet publish -c Release -o ./publish

# Create deployment package
cd publish
zip -r ../deploy.zip .
cd ..

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group vesper-rg \
  --name vesper-saas-mvp \
  --src deploy.zip
```

4. **Configure HTTPS**
```bash
# Enable HTTPS only
az webapp update \
  --resource-group vesper-rg \
  --name vesper-saas-mvp \
  --https-only true

# Add custom domain (optional)
az webapp config hostname add \
  --resource-group vesper-rg \
  --webapp-name vesper-saas-mvp \
  --hostname www.yourdomain.com

# Enable managed certificate
az webapp config ssl create \
  --resource-group vesper-rg \
  --name vesper-saas-mvp \
  --hostname www.yourdomain.com
```

### Option 2: Docker Container

#### Create Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["SaasMVP.csproj", "./"]
RUN dotnet restore "SaasMVP.csproj"
COPY . .
RUN dotnet build "SaasMVP.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SaasMVP.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SaasMVP.dll"]
```

#### Create docker-compose.yml
```yaml
version: '3.8'

services:
  web:
    build: .
    ports:
      - "80:80"
      - "443:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Host=db;Database=vesperdb;Username=postgres;Password=yourpassword
    depends_on:
      - db
    restart: unless-stopped

  db:
    image: postgres:14
    environment:
      - POSTGRES_DB=vesperdb
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=yourpassword
    volumes:
      - postgres-data:/var/lib/postgresql/data
    restart: unless-stopped

volumes:
  postgres-data:
```

#### Deploy with Docker
```bash
# Build and run
docker-compose up -d

# View logs
docker-compose logs -f

# Stop
docker-compose down
```

### Option 3: Linux Server (Ubuntu)

#### Prerequisites
- Ubuntu 20.04 or higher
- Root or sudo access

#### Steps

1. **Install .NET 9.0**
```bash
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

sudo apt-get update
sudo apt-get install -y dotnet-sdk-9.0
```

2. **Install PostgreSQL**
```bash
sudo apt-get install -y postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql

# Create database and user
sudo -u postgres psql
CREATE DATABASE vesperdb;
CREATE USER vesperuser WITH PASSWORD 'yourpassword';
GRANT ALL PRIVILEGES ON DATABASE vesperdb TO vesperuser;
\q
```

3. **Install Nginx**
```bash
sudo apt-get install -y nginx
sudo systemctl start nginx
sudo systemctl enable nginx
```

4. **Deploy Application**
```bash
# Create application directory
sudo mkdir -p /var/www/vesper
sudo chown $USER:$USER /var/www/vesper

# Publish application
dotnet publish -c Release -o /var/www/vesper

# Create systemd service
sudo nano /etc/systemd/system/vesper.service
```

Add the following content:
```ini
[Unit]
Description=Vesper SaaS MVP
After=network.target

[Service]
WorkingDirectory=/var/www/vesper
ExecStart=/usr/bin/dotnet /var/www/vesper/SaasMVP.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=vesper
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ConnectionStrings__DefaultConnection=Host=localhost;Database=vesperdb;Username=vesperuser;Password=yourpassword

[Install]
WantedBy=multi-user.target
```

5. **Configure Nginx**
```bash
sudo nano /etc/nginx/sites-available/vesper
```

Add the following content:
```nginx
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

6. **Enable and Start Services**
```bash
# Enable Nginx site
sudo ln -s /etc/nginx/sites-available/vesper /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl reload nginx

# Start application
sudo systemctl enable vesper
sudo systemctl start vesper
sudo systemctl status vesper
```

7. **Configure SSL with Let's Encrypt**
```bash
sudo apt-get install -y certbot python3-certbot-nginx
sudo certbot --nginx -d yourdomain.com -d www.yourdomain.com
```

## Post-Deployment

### Monitoring
- [ ] Set up application monitoring (Application Insights, New Relic, etc.)
- [ ] Configure database monitoring
- [ ] Set up uptime monitoring (Pingdom, UptimeRobot, etc.)
- [ ] Configure log aggregation (ELK Stack, Splunk, etc.)
- [ ] Set up alerts for errors and performance issues

### Backup
- [ ] Configure automated database backups
- [ ] Test backup restoration process
- [ ] Set up off-site backup storage
- [ ] Document backup and recovery procedures

### Performance
- [ ] Enable response compression
- [ ] Configure CDN for static assets
- [ ] Implement caching strategy
- [ ] Optimize database queries
- [ ] Add database indexes
- [ ] Configure connection pooling

### Security
- [ ] Run security scan (OWASP ZAP, Burp Suite, etc.)
- [ ] Configure Web Application Firewall (WAF)
- [ ] Set up DDoS protection
- [ ] Implement rate limiting
- [ ] Configure security headers
- [ ] Enable audit logging

## Environment Variables

For production, use environment variables instead of appsettings.json:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..."
export EmailService__ApiKey="your-sendgrid-api-key"
export EmailService__FromEmail="noreply@yourdomain.com"
export EmailService__FromName="Vesper"
export Logging__LogLevel__Default="Warning"
export Logging__LogLevel__Microsoft="Warning"
```

## Troubleshooting

### Application won't start
- Check systemd logs: `sudo journalctl -u vesper -n 50`
- Verify .NET runtime is installed: `dotnet --version`
- Check file permissions: `ls -la /var/www/vesper`

### Database connection errors
- Verify PostgreSQL is running: `sudo systemctl status postgresql`
- Test connection: `psql -h localhost -U vesperuser -d vesperdb`
- Check firewall rules: `sudo ufw status`

### Nginx errors
- Check Nginx logs: `sudo tail -f /var/log/nginx/error.log`
- Test configuration: `sudo nginx -t`
- Verify proxy settings

## Scaling Considerations

### Horizontal Scaling
- Use Azure App Service scaling or Kubernetes
- Implement session state in Redis or database
- Use load balancer (Azure Load Balancer, Nginx, etc.)
- Configure sticky sessions for SignalR

### Database Scaling
- Implement read replicas for read-heavy workloads
- Use connection pooling
- Add database indexes
- Consider database sharding for large datasets

### Caching
- Implement Redis for distributed caching
- Use CDN for static assets
- Enable response caching
- Implement output caching

## Support and Maintenance

### Regular Tasks
- [ ] Monitor application logs daily
- [ ] Review security alerts
- [ ] Check database performance
- [ ] Update dependencies monthly
- [ ] Review and rotate secrets quarterly
- [ ] Perform security audits quarterly
- [ ] Test backup restoration quarterly

### Updates
- [ ] Test updates in staging environment first
- [ ] Schedule maintenance windows
- [ ] Notify users of planned downtime
- [ ] Keep rollback plan ready
- [ ] Monitor application after updates

## Resources

- [ASP.NET Core Deployment](https://docs.microsoft.com/en-us/aspnet/core/host-and-deploy/)
- [Azure App Service](https://azure.microsoft.com/en-us/services/app-service/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Nginx Documentation](https://nginx.org/en/docs/)
- [Let's Encrypt](https://letsencrypt.org/)

