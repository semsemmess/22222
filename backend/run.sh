#!/usr/bin/env bash
set -euo pipefail
VENV_UVICORN="/workspace/.venv/bin/uvicorn"
if [ ! -x "$VENV_UVICORN" ]; then
	echo "Expected $VENV_UVICORN not found or not executable. Did you install deps?" >&2
	exit 1
fi
exec "$VENV_UVICORN" app.main:app --app-dir /workspace/backend --host 0.0.0.0 --port 8000 --reload