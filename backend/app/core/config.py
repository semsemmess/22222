from pydantic import BaseModel

class Settings(BaseModel):
    app_name: str = "My Backend"
    debug: bool = False

settings = Settings()
