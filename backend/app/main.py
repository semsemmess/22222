from fastapi import FastAPI
from app.api.v1 import router as v1_router

app = FastAPI(title="My Backend", version="0.1.0")

@app.get("/health")
def health():
    return {"status": "ok"}

app.include_router(v1_router)
