# Deploying Shawn Bookshop to your Contabo VPS (194.163.149.89)

This follows your usual pattern: zip upload via SCP → Docker Compose build → Nginx reverse proxy → Certbot SSL.

Suggested subdomain: `bookshop.denniscreatives.com` (change it below if you'd rather use something else).
Suggested internal port: **8070** (already free — chamasmart uses 8060, daktarihub uses 5050).

## 1. Upload the project

From your local machine, in the folder containing this zip:

```bash
scp ShawnBookshop.zip root@194.163.149.89:/opt/
```

## 2. SSH in and unpack

```bash
ssh root@194.163.149.89
cd /opt
mkdir -p shawnbookshop
unzip ShawnBookshop.zip -d shawnbookshop
cd shawnbookshop
```

## 3. Build and run with Docker Compose

```bash
docker compose up -d --build
```

Check it's up:

```bash
docker compose ps
docker compose logs -f shawnbookshop
```

It should log `Now listening on: http://[::]:8080` inside the container, mapped to `localhost:8070` on the host.
Quick sanity check on the VPS itself:

```bash
curl -I http://localhost:8070
```

## 4. Point DNS

In your DNS provider (wherever denniscreatives.com is managed), add an **A record**:

```
bookshop.denniscreatives.com  →  194.163.149.89
```

Give it a few minutes to propagate.

## 5. Nginx reverse proxy

Create `/etc/nginx/sites-available/bookshop.denniscreatives.com`:

```nginx
server {
    listen 80;
    server_name bookshop.denniscreatives.com;

    location / {
        proxy_pass         http://127.0.0.1:8070;
        proxy_http_version 1.1;
        proxy_set_header    Upgrade $http_upgrade;
        proxy_set_header    Connection keep-alive;
        proxy_set_header    Host $host;
        proxy_set_header    X-Real-IP $remote_addr;
        proxy_set_header    X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header    X-Forwarded-Proto $scheme;
        proxy_cache_bypass  $http_upgrade;
    }
}
```

Enable it:

```bash
ln -s /etc/nginx/sites-available/bookshop.denniscreatives.com /etc/nginx/sites-enabled/
nginx -t
systemctl reload nginx
```

## 6. SSL with Certbot

```bash
certbot --nginx -d bookshop.denniscreatives.com
```

Certbot will edit the Nginx config to redirect HTTP → HTTPS and auto-renew.

## 7. Verify

Visit `https://bookshop.denniscreatives.com` — you should land on the login page, then the Dashboard
after signing in with:
- **Email:** admin@shawnbookshop.co.ke
- **Password:** Admin@123

**Change this password immediately** (Identity's manage-account page, or via the database) since the
site is now public.

## Notes on data persistence

The SQLite database lives in a named Docker volume (`shawnbookshop-data`), not inside the container,
so `docker compose down` / rebuilds won't wipe your books, sales, or customers. To back it up:

```bash
docker run --rm -v shawnbookshop_shawnbookshop-data:/data -v $(pwd):/backup alpine \
  tar czf /backup/shawnbookshop-db-backup.tar.gz -C /data .
```

## Redeploying after code changes

```bash
cd /opt/shawnbookshop
git pull   # or re-upload/unzip the updated files
docker compose up -d --build
```

## Optional: switch to a different port or subdomain

Change the left-hand side of `"8070:8080"` in `docker-compose.yml`, and the `proxy_pass` port and
`server_name` in the Nginx config to match, then reload Nginx.
