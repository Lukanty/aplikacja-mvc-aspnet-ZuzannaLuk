#!/bin/sh
set -e

# Extract the SQLite file path from ConnectionStrings__DefaultConnection
# (the same "DataSource=...;Cache=Shared" format appsettings.json itself
# uses) so this script and the app always agree on which file to open --
# falls back to the exact same "app.db" (relative to /app, this image's
# WORKDIR) appsettings.json's own ConnectionStrings:DefaultConnection
# falls back to when the env var isn't set (e.g. CI's bare `docker run`
# smoke test, which doesn't set docker-compose.yml's persistent /data
# override).
CONN="${ConnectionStrings__DefaultConnection:-DataSource=app.db;Cache=Shared}"
DB_FILE=$(echo "$CONN" | sed -n 's/.*DataSource=\([^;]*\).*/\1/p')

if [ ! -f "$DB_FILE" ]; then
  echo "No existing database at $DB_FILE -- initializing from migrations applied at build time."
  mkdir -p "$(dirname "$DB_FILE")"
  cp /app/seed/app.db "$DB_FILE"
fi

exec "$@"
